using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MONTER.Services.Notification;
using System.Runtime.InteropServices;
using System.Security.Claims;

namespace MONTER.Controllers.Notification_API
{
    [Route("api/[controller]")]
    [ApiController]
    public class FCMController : ControllerBase
    {
        private Notification notif;

        public FCMController(Notification notification)
        {
            notif = notification;
        }

        [HttpPost("sendtoken")]
        public async Task<IActionResult> sendToken(string token, string platform)
        {
            if (await notif.IsExists(token, User.FindFirst(ClaimTypes.NameIdentifier).Value))
                return Ok();
            
            await notif.CreateToken(token, User.FindFirst(ClaimTypes.NameIdentifier).Value, platform);
            return Ok();

        }

    }
}
