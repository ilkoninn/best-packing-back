using App.API.Middlewares;
using App.Business.Helpers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

namespace App.API
{
    public static class ApiDependencyInjection
    {

        public static void AddSwagger(this IServiceCollection services)
        {
            services.AddSwaggerGen(opt =>
            {
                opt.SchemaFilter<EnumSchemaFilter>();
            });

            services.AddCors(options =>
            {
                options.AddPolicy("AllowReactApp", builder =>
                {
                    builder.WithOrigins(
                        "http://127.0.0.1:5500",
                        "http://127.0.0.1:3000",
                        "http://localhost:5173",
                        "http://localhost:5076",
                        "https://ilkoninn01-001-site1.htempurl.com/",
                        "http://ilkoninn01-001-site1.htempurl.com/"
                    )
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .AllowCredentials();
                });
            });
        }

        public static void AddMiddlewares(this IApplicationBuilder builder)
        {
            builder.UseMiddleware<GlobalExceptionHandlerMiddleware>();
            builder.UseMiddleware<XSSProtectionMiddleware>();
        }
    }
}