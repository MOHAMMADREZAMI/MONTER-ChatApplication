using FirebaseAdmin.Messaging;
using FirebaseAdmin.Messaging;
using Microsoft.EntityFrameworkCore;
using MONTER.Data;
using MONTER.Migrations;
using MONTER.Models;

namespace MONTER.Services.Notification
{
    public class Notification
    {
        private AppDbContext db;
        public Notification(AppDbContext context)
        {
            db = context;
        }


        public async Task<bool> IsExists(string token,string username)
        {
            if (await db.Devices.AnyAsync(x => x.username.Equals(username) && x.token.Equals(token)))
                return true;

            return false;
        }

        public async Task CreateToken(string token,string username , string platform)
        {
            Models.Devices device = new Models.Devices()
            {
                token = token,
                username = username,
                platform = platform
            };

            await db.Devices.AddAsync(device);
            await db.SaveChangesAsync();

        }

        public async Task<BatchResponse> SendNotification(string username , string from,string text)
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

             return await FirebaseMessaging.DefaultInstance.SendEachForMulticastAsync(message);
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


    }
}
