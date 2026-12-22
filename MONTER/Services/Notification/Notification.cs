using FirebaseAdmin.Messaging;
using FirebaseAdmin.Messaging;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using MONTER.Data;
using MONTER.Migrations;
using MONTER.Models;
using System.Security.Claims;

namespace MONTER.Services.Notification
{
    public class Notification
    {

        IHubContext<MONTER.Hubs.Notification> hub;
        private AppDbContext db;
        public Notification(AppDbContext context, IHubContext<MONTER.Hubs.Notification> notif)
        {
            db = context;
            hub = notif;
        }


        public async Task<bool> IsExists(string token,string DeviceId)
        {
            if (await db.Devices.AnyAsync(x => x.DeviceId.Equals(DeviceId) && x.token.Equals(token)))
                return true;

            return false;
        }

        public async Task CreateToken(string token,string username , string platform, string DeviceId)
        {
            if(await db.Devices.AnyAsync(x => x.DeviceId.Equals(DeviceId)))
            {
                Devices device = await db.Devices.FirstOrDefaultAsync(x => x.DeviceId.Equals(DeviceId));
                device.token = token;
                await db.SaveChangesAsync();
                return;
            }

            Devices devices = new Devices()
            {
                DeviceId = DeviceId,
                platform = platform,
                token = token,
                username = username,
            };

            await db.Devices.AddAsync(devices);
            await db.SaveChangesAsync();
        }

        public async Task SendNotification(string username , string from,string text , bool isGroup)
        {
            if (await db.Devices.AnyAsync(x => x.username.Equals(username) && x.platform.Equals("Android")))
            {
                List<string> tokens = await db.Devices.Where(x => x.username.Equals(username)).Select(x => x.token).ToListAsync();

                var message = new FirebaseAdmin.Messaging.MulticastMessage
                {
                    Tokens = tokens,


                    Notification = new FirebaseAdmin.Messaging.Notification
                    {
                        Title = from,
                        Body = text
                    },

                    Android = new AndroidConfig
                    {
                        Priority = Priority.High
                    }
                };

                FirebaseMessaging.DefaultInstance.SendEachForMulticastAsync(message);
            }

            if (await db.Devices.AnyAsync(x => x.username.Equals(username) && x.platform.Equals("Windows")))
            {
                if(isGroup)
                    await hub.Clients.User(username).SendAsync("ReceiveNotification", $"({from}) "+ text);
                else
                    await hub.Clients.User(username).SendAsync("ReceiveNotification", from + " : " + text);
            }


                return;
        }
        
        public async Task deletetokens(BatchResponse response , string username)
        {
            List<string> tokens = await db.Devices.Where(x => x.username.Equals(username)).Select(x => x.token).ToListAsync();

            for (int i = 0; i < response.Responses.Count; i++)
            {
                var result = response.Responses[i];

                if (!result.IsSuccess)
                {
                    Devices devices = await db.Devices.FirstOrDefaultAsync(x => x.token.Equals(tokens[i]));
                    db.Devices.Remove(devices);
                    await db.SaveChangesAsync();
                }
                
            }
        }

        public async Task Send(string target,int chatid,string username , string content, string filename )
        {
            // check isGroup or isOneChat
            if (target != "")
            {
                //OneChat
                if (await db.Devices.AnyAsync(x => x.username.Equals(target) && x.chatid.Equals(chatid)) != true)
                {
                    await SendNotification(target, username,content,false);
                }
            }
            else
            {
                //Group

                //variable
                List<string> memberTargets = new List<string>();
                string groupname;

                List<string> members = await db.chatMember.Where(x => x.chatid.Equals(chatid)).Select(x => x.username).ToListAsync();
                MONTER.Models.Chat_Member chat_Member = await db.chatMember.FirstOrDefaultAsync(x => x.chatid.Equals(chatid));
                groupname = chat_Member.GroupName;

                for (int i = 0; i < members.Count; i++)
                {
                    if (await db.Devices.AnyAsync(x => x.username.Equals(members[i]) && x.chatid.Equals(chatid)) != true)
                        memberTargets.Add(members[i]);
                }

                for (int i = 0; i < memberTargets.Count; i++)
                {
                    await SendNotification(memberTargets[i], groupname,
                        content == null || content == ""
                        ? $"{username} : {filename}"
                        : $"{username} : {content}",true);
                }
            }
        }


    }
}
