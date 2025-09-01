using OAuth.Models.Dashboard;
using System.Security.Claims;

namespace OAuth.Services.User
{
    public interface IUserInformationService
    {
        UserModel? GetUserInfo(ClaimsPrincipal user);
    }
    public class UserInformationService : IUserInformationService
    {
        public UserModel? GetUserInfo(ClaimsPrincipal user)
        {
            if (user.Identity != null && user.Identity.IsAuthenticated)
            {
                return new UserModel
                {
                    Name = user.Identity.Name,
                    Email = user.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email || c.Type == "email")?.Value,
                    ProfilePicture = user.Claims.FirstOrDefault(c => c.Type == "urn:google:picture" || c.Type == "picture")?.Value
                };
            }

            return null;
        }

    }
}