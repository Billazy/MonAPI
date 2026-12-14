
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using MonAPI.Data;
using MonAPI.Services;
using MonAPI.Keys;

namespace MonAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // 1. Base de données
            builder.Services.AddDbContext<MaBaseDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("MaBase")));

            // 2. Identity
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
                .AddEntityFrameworkStores<MaBaseDbContext>()
                .AddDefaultTokenProviders();

            // 3. Authentification JWT avec RSA
            builder.Services.AddAuthentication()
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters =
                        new TokenValidationParameters
                        {
                            ValidateIssuer = true,
                            ValidIssuer = builder.Configuration["Jwt:Issuer"],

                            ValidateAudience = true,
                            ValidAudience = "MonClient",

                            ValidateLifetime = true,
                            ClockSkew = TimeSpan.Zero,

                            ValidateIssuerSigningKey = true,
                            IssuerSigningKey = new RsaSecurityKey(
                                RsaKeyProvider.GetPublicKey())
                        };
                });

            // 4. Services
            builder.Services.AddControllers();
            builder.Services.AddScoped<JwtService>();

            // 5. Swagger
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "Authentification avec JWT"
                });

                c.AddSecurityRequirement(document =>
                    new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                    });
            });

            // 6. Construction de l'application
            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // 7. Middleware
            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
