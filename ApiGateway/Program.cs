using Ocelot.Middleware;

namespace ApiGateway
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

            var app = builder.Build();
            
            app.UseOcelot();

            //app.MapGet("/", () => "Hello World!");
            app.UseMiddleware<SignHttpsRequest>();
            app.Run();
        }
    }
}
