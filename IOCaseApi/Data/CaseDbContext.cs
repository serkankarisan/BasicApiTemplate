using Microsoft.EntityFrameworkCore;

namespace IOCaseApi.Data
{
    public class CaseDbContext : DbContext
    {
        public CaseDbContext(DbContextOptions<CaseDbContext> options) : base(options) { }
    }
}
