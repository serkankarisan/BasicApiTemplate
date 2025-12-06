using IOCaseApi.Data;
using IOCaseApi.DataAccess.Auth;
using IOCaseApi.Services.Auth;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --------------------
// SERVICES (KURULUM)
// --------------------

// DbContext
builder.Services.AddDbContext<CaseDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Repository + Service registration
builder.Services.AddScoped<ILoginRepository, LoginRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();

// Controllers, Swagger, etc.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// --------------------
// APP PIPELINE
// --------------------

var app = builder.Build();

#if DEBUG
//if (app.Environment.IsDevelopment())
//{
app.UseSwagger();
app.UseSwaggerUI();
//}
#endif

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
