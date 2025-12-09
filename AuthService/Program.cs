
using AuthService.Interfaces;
using Database;
using SharedLibrary.Middlewares;
using SharedLibrary.Services;
using SharedLibrary.Services.Validators;

namespace AuthService
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddDbContext<AppDbContext>();
            builder.Services.AddScoped<IPasswordHasher,PasswordHasher>();
            builder.Services.AddScoped<UserValidator>();
            builder.Services.AddScoped<ITokenProvider,Services.JwtProvider>();
            builder.Services.AddScoped<IAuthService,Services.AuthService>();
            

            
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }
            
            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.UseMiddleware<CheckApiGatewaySign>();

            app.Run();
        }
    }
}
