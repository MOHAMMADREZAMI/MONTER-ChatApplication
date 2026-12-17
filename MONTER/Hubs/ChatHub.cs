using System.ComponentModel;
using System.Security.Claims;
using FirebaseAdmin.Messaging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using MONTER.Data;
using MONTER.Models;
using MONTER.Services.Message;
using MONTER.Services.Notification;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace MONTER.Hubs
{
    public class ChatHub : Hub
    {
        private AppDbContext db;
        private Messager messager;
        private MONTER.Services.Notification.Notification notif;
        public ChatHub (AppDbContext context, Messager _messager, MONTER.Services.Notification.Notification notification)
        {
            db = context;
            messager = _messager;
            notif = notification;
        }

        [Authorize]
        public override async Task OnConnectedAsync()
        {
            await base.OnConnectedAsync();
        }

        [Authorize]
        public async Task<int> joinChat(string targetUsername = "" , int Groupchatid = 0)
        {
            int chatid = 0;
            if (targetUsername != "")
            {
                chatid = await messager.GetChat(Context.User.FindFirst(ClaimTypes.NameIdentifier).Value, targetUsername);
                await Groups.AddToGroupAsync(Context.ConnectionId, chatid +"room");
                User user = await db.User.FirstOrDefaultAsync(x => x.username.Equals(Context.User.FindFirst(ClaimTypes.NameIdentifier).Value));
                user.currentchatid = chatid;
                await db.SaveChangesAsync();
                return chatid;
            }
            else
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, Groupchatid + "room");
                User user = await db.User.FirstOrDefaultAsync(x => x.username.Equals(Context.User.FindFirst(ClaimTypes.NameIdentifier).Value));
                user.currentchatid = Groupchatid;
                await db.SaveChangesAsync();
                return 0;
            }            
        }

        [Authorize]
        public async Task SendMessage(string content,int chatid,string target = "" ,string fileName = null,byte[] File = null)
        {
            string filePath = "";

            if (File != null && File.Length > 0)
            {
                string folder = Path.Combine(
                    "wwwroot", "Uploads", "File");

                Directory.CreateDirectory(folder);

                string newFileName = Guid.NewGuid().ToString()
                                   + Path.GetExtension(fileName);

                string path = Path.Combine(folder, newFileName);

                await System.IO.File.WriteAllBytesAsync(path, File);

                filePath = "Uploads/File/" + newFileName;
            }

            Models.Message message = new Models.Message()
            {
                chatid = chatid,
                Content = content,
                Sender = Context.User.FindFirst(ClaimTypes.NameIdentifier).Value,
                Receiver = target,
                SentAt = DateTime.UtcNow,
                File = filePath
            };

            
            // check isGroup or isOneChat
            if(target != "")
            {
                //OneChat
                User user = await db.User.FirstOrDefaultAsync(x => x.username.Equals(target));
                if (user.currentchatid != chatid)
                {
                    BatchResponse response = await notif.SendNotification(target, Context.User.FindFirst(ClaimTypes.NameIdentifier).Value, content);
                    await notif.deletetokens(response, target);
                }
            }
            else
            {
                //Group

                //variable
                List<string> memberTargets = new List<string>();
                string groupname;

                List<string> members = await db.chatMember.Where(x => x.chatid.Equals(chatid)).Select(x => x.username).ToListAsync();
                Chat_Member chat_Member = await db.chatMember.FirstOrDefaultAsync(x => x.chatid.Equals(chatid));
                groupname = chat_Member.GroupName;

                for (int i = 0; i < members.Count; i++)
                {
                    User user = await db.User.FirstOrDefaultAsync(x => x.username.Equals(members[i]));

                    if (user.currentchatid != chatid)
                        memberTargets.Add(user.username);
                }

                for(int i = 0; i < memberTargets.Count; i++)
                {
                    BatchResponse response = await notif.SendNotification(memberTargets[i], groupname,
                        content == null || content == ""
                        ? $"{Context.User.FindFirst(ClaimTypes.NameIdentifier).Value} : {fileName}" 
                        : $"{Context.User.FindFirst(ClaimTypes.NameIdentifier).Value} : {content}");
                }
            }

            await messager.SaveMessage(message);

            await Clients.Group(chatid + "room")
                .SendAsync("ReceiveMessage", message);
        }

        [Authorize]
        public async Task LeaveChat(int chatid)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, chatid + "room");

            User user = await db.User.FirstOrDefaultAsync(x => x.username.Equals(Context.User.FindFirst(ClaimTypes.NameIdentifier).Value));
            user.currentchatid = null;
            await db.SaveChangesAsync();

        }

        [Authorize]
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            User user = await db.User.FirstOrDefaultAsync(u => u.username == Context.User.FindFirst(ClaimTypes.NameIdentifier).Value);
            user.connectionId = string.Empty;
            user.status = "Offline";
            user.currentchatid = null;


            await db.SaveChangesAsync();

            await base.OnDisconnectedAsync(exception);
        }

    }
}
