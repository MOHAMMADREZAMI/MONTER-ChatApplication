using Microsoft.AspNetCore.Authorization;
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

        [Authorize]
        [HttpPost("sendtoken")]
        public async Task<IActionResult> sendToken( string platform, string token = "")
        {
            if (await notif.IsExists(token , User.FindFirst("InstallationId")?.Value))
                return Ok();
            
            await notif.CreateToken(token, User.FindFirst(ClaimTypes.NameIdentifier).Value, platform, User.FindFirst("InstallationId")?.Value);
            return Ok();

        }

    }
}
