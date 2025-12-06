using IOCaseApi.DataAccess.Auth;
using IOCaseApi.Models;
using IOCaseApi.Models.Auth;

namespace IOCaseApi.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly ILoginRepository _loginRepository;

        public AuthService(ILoginRepository loginRepository)
        {
            _loginRepository = loginRepository;
        }

        public async Task<ApiEnvelope<LoginResponse>> LoginAsync(LoginRequest request)
        {
            var user = await _loginRepository.LoginAsync(request.Username, request.Password);

            if (user == null)
            {
                return new ApiEnvelope<LoginResponse>
                {
                    Success = false,
                    Message = "Giriş işlemi başarısız!"
                };
            }
            return new ApiEnvelope<LoginResponse>
            {
                Success = true,
                Message = "Login başarılı.",
                Data = user
            };
        }
    }
}
