using IOCaseApi.Models;
using IOCaseApi.Models.Auth;

namespace IOCaseApi.Services.Auth
{
    public interface IAuthService
    {
        Task<ApiEnvelope<LoginResponse>> LoginAsync(LoginRequest request);
    }
}
