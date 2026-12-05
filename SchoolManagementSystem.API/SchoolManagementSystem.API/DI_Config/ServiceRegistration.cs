using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SchoolManagementSystem.Application.Interfaces;
using SchoolManagementSystem.Application.Services;
using SchoolManagementSystem.Core.ApplicationUser;
using SchoolManagementSystem.Core.Entities.Authorization;
using SchoolManagementSystem.Core.Entities.SchoolEntities;
using SchoolManagementSystem.Core.ViewModels;
using SchoolManagementSystem.Infrastructure.CommonUtilities;
using SchoolManagementSystem.Infrastructure.Database;
using SchoolManagementSystem.Infrastructure.Interfaces;
using SchoolManagementSystem.Infrastructure.Mapper;
using SchoolManagementSystem.Infrastructure.Middlewares;
using SchoolManagementSystem.Infrastructure.Services;
using System.Text;

namespace SchoolManagementSystem.API.DI_Config
{
    public static class ServiceRegistration
    {
        public static IServiceCollection CustomeServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Auto Mapper Configurations
            services.AddAutoMapper(typeof(MappingProfile));

            // Email Service Configuration
            services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));

            #region Cors Configurations
            services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy", builder =>
                {
                    builder.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader();
                });
            });
            #endregion

            #region Session Configurations
            services.AddDistributedMemoryCache();
            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });
            #endregion

            #region Swegger Auth Input configuration
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms
            services.AddEndpointsApiExplorer();

            services.AddSwaggerGen(c =>
             {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "School Manager API Title", Version = "v1" });

                // Configure Swagger to use JWT Bearer authentication
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "Please enter into field the word 'Bearer' following by space and the JWT token",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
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
                            },
                            Scheme = "oauth2",
                            Name = "Bearer",
                            In = ParameterLocation.Header
                        },
                        new List<string>()
                    }
                });
            });
            #endregion

            #region IDdentity Configurations
            services.AddIdentity<AppUser,AppRole>(o =>
            {
                o.Password.RequireDigit = false;
                o.Password.RequireLowercase = false;
                o.Password.RequireUppercase = false;
                o.Password.RequireNonAlphanumeric = false;
                o.Password.RequiredLength = 6;
                o.User.RequireUniqueEmail = true;
            }).AddEntityFrameworkStores<SchoolAppDbContext>()
            .AddDefaultTokenProviders();
            #endregion

            #region JWT COnfigurations
            var jwtSettings = configuration.GetSection("JWTSettings").Get<JwtSettings>();
            if (jwtSettings == null || string.IsNullOrEmpty(jwtSettings.Key))
            {
                throw new InvalidOperationException("JWT secret key is not configured");
            }

            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key));

            services.AddAuthentication(opt =>
            {
                opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true, // You have this true, so you MUST supply ValidAudience below
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = jwtSettings.ValidIssuer,
                    ValidAudience = jwtSettings.ValidAudience, // <-- ADD THIS: Point it to your JWT settings audience config
                    IssuerSigningKey = secretKey,

                    // Forces validation to strictly check the exact claim strings 
                    RoleClaimType = System.Security.Claims.ClaimTypes.Role,
                    NameClaimType = System.Security.Claims.ClaimTypes.Name
                };
                options.Events = new JwtBearerEvents
                {
                    OnChallenge = context =>
                    {
                        context.HandleResponse();
                        context.Response.StatusCode = 401;
                        context.Response.ContentType = "application/json";
                        var result = System.Text.Json.JsonSerializer.Serialize(new
                        {
                            message = "You are not authorize to access this resource. Please authenticate."
                        });
                        return context.Response.WriteAsync(result);
                    },
                };
            });
            #endregion

            #region DI Configurations
            services.AddTransient<ITokenService, TokenService>();
            services.AddTransient<IFileUploadService, FileUploadService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ISchoolContext, SchoolContext>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IRolePermissionService, RolesPermissionsService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<ISchoolService, SchoolService>();

            #endregion

            return services;
        }
    }
}
