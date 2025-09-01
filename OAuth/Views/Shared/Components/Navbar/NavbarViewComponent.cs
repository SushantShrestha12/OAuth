using Microsoft.AspNetCore.Mvc;
using OAuth.Models.Dashboard;
using OAuth.Services.User;

namespace OAuth.Views.Shared.Components.Navbar
{
    public class NavbarViewComponent : ViewComponent
    {
        private readonly ILogger<NavbarViewComponent> _logger;
        private readonly IUserInformationService _userInformationService;
        public NavbarViewComponent(IUserInformationService userInformationService, ILogger<NavbarViewComponent> logger)
        {
            _userInformationService = userInformationService;
            _logger = logger;
        }

        public IViewComponentResult Invoke()
        {
            try
            {
                UserModel? userInfo = _userInformationService.GetUserInfo(HttpContext.User);

                return View(userInfo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in NavbarViewComponent: {ex.Message}");
                return View(null);
            }
        }
    }
}
