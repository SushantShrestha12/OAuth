using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Mvc;

namespace OAuth.Controllers.Auth
{
    public class AuthController : Controller
    {
        [HttpGet("/")]
        public IActionResult Login()
        {
            return View();
        }

        public IActionResult GoogleLogin(string? returnUrl = "/")
        {
            // This triggers Google OAuth
            var props = new AuthenticationProperties
            {
                RedirectUri = returnUrl ?? "/"
            };
            return Challenge(props, GoogleDefaults.AuthenticationScheme);
        }

        public IActionResult Signup()
        {
            return View();
        }
    }
}
