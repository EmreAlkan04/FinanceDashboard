using AspNet.Security.OAuth.Apple;
using FinanceDashboard.Client.Model;
using FinanceDashboard.Model;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Namotion.Reflection;

namespace FinanceDashboard.Controllers
{
    [Route("account")]
    public class AccountController : ControllerBase
    {
        [HttpGet("login")]
        public IActionResult Login([FromQuery] string returnUrl = "/")
        {
            //var redirectUri = Url.IsLocalUrl(returnUrl) ? returnUrl : "/";
            var redirectUri = "/";
            var properties = new AuthenticationProperties { RedirectUri = redirectUri };

            return Challenge(properties, AppleAuthenticationDefaults.AuthenticationScheme);
        }

        [HttpGet("logout")]
        public IActionResult Logout([FromQuery] string returnUrl = "/")
        {
            var redirectUri = Url.IsLocalUrl(returnUrl) ? returnUrl : "/";
            var properties = new AuthenticationProperties { RedirectUri = redirectUri };

            return SignOut(properties, CookieAuthenticationDefaults.AuthenticationScheme);
        }

        //[HttpGet("user")]
        //public IActionResult GetProfil()
        //{
        //    var user = User;

        //    string userId = user.Claims.Where(s => s.Type == "sub").First().Value;
        //    string userEmail = user.Claims.Where(s => s.Type == "email").First().Value;
        //    bool userVerified = bool.Parse(user.Claims.Where(s => s.Type == "email_verified").First().Value);

        //    UserModel userModel = new UserModel(userId, userEmail, userVerified, null, null);

        //    return Ok(userModel);
        //}
    }
}
