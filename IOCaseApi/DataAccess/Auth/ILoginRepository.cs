using IOCaseApi.Models.Auth;

namespace IOCaseApi.DataAccess.Auth
{
    public interface ILoginRepository
    {
        Task<LoginResponse?> LoginAsync(string email, string password);
    }
}
