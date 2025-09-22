using mini_ecom.Shared;
using System.Threading.Tasks;

namespace mini_ecom.Server.Services
{
    public interface IAuthService
    {
        Task<ServiceResponse<int>> Register(User user, string password);
        Task<bool> UserExists(string email);
        Task<ServiceResponse<string>> Login(string email, string password);
    }
}
