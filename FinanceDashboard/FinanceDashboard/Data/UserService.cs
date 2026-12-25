using FinanceDashboard.Model;

namespace FinanceDashboard.Data
{
    public class UserService(IHttpContextAccessor httpContextAccessor) : IUserService
    {
        string? IUserService.UserId => httpContextAccessor.HttpContext?.User.Claims
            .Where(c => c.Type == "sub").FirstOrDefault()?.Value;

        public UserModel GetUserInformation()
        {
            var user = httpContextAccessor.HttpContext?.User;

            UserModel userModel = new UserModel(
                user.Claims.Where(s => s.Type == "sub").First().Value,
                user.Claims.Where(s => s.Type == "email").First().Value,
                bool.Parse(user.Claims.Where(s => s.Type == "email_verified").First().Value),
                null,
                null);

            return userModel;
        }
    }

    public interface IUserService
    {
        string? UserId { get; }
        UserModel GetUserInformation();

    }
}
