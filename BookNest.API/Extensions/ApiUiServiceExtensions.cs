using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using Scalar.AspNetCore;

namespace BookNest.API.Extensions
{
    public static class ApiUiServiceExtensions
    {
        /// <summary>
        /// Registers Swagger + OpenAPI services
        /// </summary>
        public static IServiceCollection AddApiUi(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "BookNest API",
                    Version = "v1"
                });

                // JWT Support
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter: Bearer {JWT token}"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
            });

            return services;
        }

        /// <summary>
        /// Enables Swagger + Scalar UI middleware
        /// </summary>
        public static WebApplication UseApiUi(this WebApplication app)
        {
            app.UseSwagger(c =>
            {
                c.RouteTemplate = "openapi/{documentName}.json";
            });

            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/openapi/v1.json", "BookNest API v1");
                c.RoutePrefix = "swagger";
            });

            app.MapScalarApiReference(options =>
            {
                options.Title = "BookNest API (Scalar)";
                options.Theme = ScalarTheme.BluePlanet;
                options.DefaultHttpClient =
                    new(ScalarTarget.Http, ScalarClient.Http11);
            });

            return app;
        }
    }
}
