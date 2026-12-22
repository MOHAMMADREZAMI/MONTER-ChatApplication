using System.Data.SqlTypes;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MONTER.Data;
using MONTER.Services.Auth;

namespace MONTER.Controllers.AAA_API
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private SignUp ASignUp;
        private Login ALogin;
        private HashingService Hasher;

        public AuthController(SignUp signUp,Login login , HashingService _hash)
        {
            ASignUp = signUp;
            ALogin = login;
            Hasher = _hash;
            
        }


        [HttpPost("signup")]
        public async Task<IActionResult> SignUp(string username , string password,string email)
        {
            if (await ASignUp.isEmailAvailable(email))
                return BadRequest("This email is already using");

            if (await ASignUp.isUsernameAvailable(username))
                return BadRequest("This Username is already using");

            await ASignUp.CreateAccount(new Models.User
            {
                username = username,
                password = Hasher.HashingPassword(password),
                email = email,
                connectionId = string.Empty,
                description = string.Empty,
                Profile = string.Empty,
                status = "Offline"

            });

            return Ok("Account Created");
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login(string email, string password,string InstallationId)
        {
            if (await ALogin.IsAccountUnavailable(email))
                return BadRequest("Your Email/Password is Worng");

            if (await ALogin.IsPasswordFalse(email,password))
                return BadRequest("Your Email/Password is Worng");

            return Ok(await ALogin.CreateToken(email,InstallationId));

        }

    }
}
