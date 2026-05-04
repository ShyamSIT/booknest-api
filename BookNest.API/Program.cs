using BookNest.API.Extensions;
using BookNest.API.Middleware;
using BookNest.Infrastructure.CommonService.RegisterService;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace BookNest.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            string CORSOpenPolicy = "OpenCORSPolicy";

            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddInfrastructure(builder.Configuration);
            builder.Services.AddApplicationRateLimiting();
            // Add CORS services
            builder.Services.AddCors(options =>
            {
                options.AddPolicy(CORSOpenPolicy,
                    policy =>
                    {
                        policy.WithOrigins("https://localhost:4200", "http://localhost:4200", "https://booknest1.pages.dev") // Your Angular app URL
                              .AllowAnyMethod()
                              .AllowAnyHeader()
                              .AllowCredentials(); // If using cookies/auth
                    });
            });


            //Jwt tokens
            var key = Encoding.UTF8.GetBytes(builder.Configuration["JwtConfig:Key"]!);
            builder.Services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(x =>
            {   
                x.RequireHttpsMetadata = false;
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };
                x.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
                        {
                            context.Response.Headers.Add("Token-Expired", "true");
                        }
                        return Task.CompletedTask;
                    }
                };
            });

            builder.Services.AddControllersWithViews()
              .AddJsonOptions(options =>
              {
                  options.JsonSerializerOptions.PropertyNamingPolicy = null;
              });

            builder.Services.AddControllers();
            
            // Register Middlewares
            builder.Services.AddTransient<GlobalExceptionMiddleware>();
            builder.Services.AddTransient<RequestLoggingMiddleware>();
            builder.Services.AddTransient<JwtTokenMiddleware>();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

            //builder.Services.AddEndpointsApiExplorer();
            //builder.Services.AddSwaggerGen(c =>
            //{
            //    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo { Title = "BookNest API", Version = "v1" });
            //});

            builder.Services.AddApiUi();

            var app = builder.Build();

            // 1. Global Exception Handler (Must be first)
            app.UseMiddleware<GlobalExceptionMiddleware>();

            // 2. Request Logging
            app.UseMiddleware<RequestLoggingMiddleware>();

            // Enable API UI (Swagger & Scalar)
            app.UseApiUi();

            // HTTP direction
            app.UseHttpsRedirection();

            // Routing & CORS
            app.UseRouting();
            app.UseCors(CORSOpenPolicy);
            app.UseApplicationRateLimiting();

            // Authentication & Authorization
            app.UseAuthentication();
            app.UseAuthorization();

            // 3. User Context Enrichment
            app.UseMiddleware<JwtTokenMiddleware>();

            // End points
            app.MapControllers();

            app.Run();
        }
    }
}
