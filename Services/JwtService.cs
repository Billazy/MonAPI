
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MonAPI.Data;
using MonAPI.Keys;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
namespace MonAPI.Services
{
    public class JwtService
    {
        private readonly IConfiguration _configuration;
        private readonly MaBaseDbContext _context;

        public JwtService(IConfiguration configuration, MaBaseDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }

        public string GenerateToken(string username, string audience, List<Claim> userClaims)
        {
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(
                    JwtRegisteredClaimNames.Iat,
                    DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
                    ClaimValueTypes.Integer64)
            }.Union(userClaims);

            var credentials = new SigningCredentials(
                new RsaSecurityKey(RsaKeyProvider.GetPrivateKey()),
                SecurityAlgorithms.RsaSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        private string HashRefreshToken(string token)
        {
            var bytes = Encoding.UTF8.GetBytes(token);
            var hash = SHA256.HashData(bytes);

            return Convert.ToBase64String(hash);
        }

        public string GenerateRefreshToken()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        }

        public async Task SaveRefreshToken(string username, string token)
        {
            var refreshToken = new RefreshTokens
            {
                Username = username,
                TokenHash = HashRefreshToken(token),
                Expires = DateTime.UtcNow.AddDays(7),
                IsRevoked = false
            };

            _context.RefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> IsValidRefreshToken(string username, string token)
        {
            var tokenHash = HashRefreshToken(token);

            var storedToken = await _context.RefreshTokens
                .SingleOrDefaultAsync(rt =>
                    rt.Username == username &&
                    rt.TokenHash == tokenHash);

            return storedToken != null &&
                   !storedToken.IsExpired &&
                   !storedToken.IsRevoked;
        }

        public async Task RevokeRefreshToken(string token)
        {
            var tokenHash = HashRefreshToken(token);

            var storedToken = await _context.RefreshTokens
                .SingleOrDefaultAsync(rt => rt.TokenHash == tokenHash);

            if (storedToken != null)
            {
                storedToken.IsRevoked = true;
                await _context.SaveChangesAsync();
            }
        }

        public bool IsValidAudience(string audience)
        {
            return !string.IsNullOrEmpty(audience) &&
                _context.AuthorizedApplications.Any(app =>
                    app.Audience.ToUpper() == audience.ToUpper());
        }

        public string[] GetAuthorizedAudiences()
        {
            return _context.AuthorizedApplications
                .Select(app => app.Audience)
                .ToArray();
        }
    }
}
