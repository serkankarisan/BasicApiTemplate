using IOCaseApi.Data;
using IOCaseApi.Models.Auth;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace IOCaseApi.DataAccess.Auth
{
    public class LoginRepository : ILoginRepository
    {
        private readonly CaseDbContext _context;

        public LoginRepository(CaseDbContext context)
        {
            _context = context;
        }
        public async Task<LoginResponse?> LoginAsync(string email, string passWord)
        {
            var users = await pCaseLogin(email, passWord);
            return users?.FirstOrDefault();
        }

        public async Task<List<LoginResponse>> pCaseLogin(string email, string passWord)
        {
            try
            {

                // @Email parametresi
                var emailParam = new SqlParameter
                {
                    ParameterName = "@Email",
                    SqlDbType = SqlDbType.NVarChar,
                    Direction = ParameterDirection.Input,
                    Size = 50,
                    Value = (object?)email ?? DBNull.Value
                };

                // @PassWord parametresi
                var passWordParam = new SqlParameter
                {
                    ParameterName = "@PassWord",
                    SqlDbType = SqlDbType.NVarChar,
                    Direction = ParameterDirection.Input,
                    Size = 32,
                    Value = (object?)passWord ?? DBNull.Value
                };

                // OUTPUT param @procResult
                var procResultParam = new SqlParameter
                {
                    ParameterName = "@procResult",
                    SqlDbType = SqlDbType.Int,
                    Direction = ParameterDirection.Output
                };
                var connection = _context.Database.GetConnectionString();
                var procResultData = await _context.Database
                    .SqlQueryRaw<LoginResponse>(
                        "EXEC @procResult = [dbo].[pCaseLogin] @Email, @PassWord",
                        procResultParam, emailParam, passWordParam
                    )
                    .ToListAsync();

                return procResultData;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
