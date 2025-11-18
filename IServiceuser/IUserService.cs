using MyFlutterAPI.Model;

namespace MyFlutterAPI.IServiceuser
{
    public interface IUserService
    {
        //  Task<Registration> RegisterUserAsync(Registration model);
        Task<int> RegisterUserAsync(Registration model);
    }
}
