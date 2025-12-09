using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLibrary.Middlewares
{
    public class CheckApiGatewaySign(RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            var signed = context.Request.Headers["ApiGateway"];

            if(signed.FirstOrDefault() is null)
            {
                context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                await context.Response.WriteAsync("Доступен доступ только через API Gateway");
            }
            await next(context);
        }
    }
}
