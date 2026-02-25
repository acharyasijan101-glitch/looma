using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using LoomaBackend.Models;

namespace LoomaBackend.Services
{
    public interface ITokenService
    {
        string CreateToken(User user);
        string CreateImpersonationToken(User targetUser, string impersonatorId);
    }

    public class TokenService : ITokenService
    {
        private readonly IConfiguration _config;

        public TokenService(IConfiguration config)
        {
            _config = config;
        }

        public string CreateToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email ?? ""),
                new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
                new Claim("IsArtisan", user.IsArtisan.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                _config["JWT:Secret"] ?? throw new InvalidOperationException("JWT Secret not configured")));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = creds,
                Issuer = _config["JWT:Issuer"],
                Audience = _config["JWT:Audience"]
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }

        public string CreateImpersonationToken(User targetUser, string impersonatorId)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, targetUser.Id),
                new Claim(ClaimTypes.Email, targetUser.Email ?? ""),
                new Claim(ClaimTypes.Name, $"{targetUser.FirstName} {targetUser.LastName}"),
                new Claim("IsArtisan", targetUser.IsArtisan.ToString()),
                new Claim("IsImpersonating", "true"),
                new Claim("ImpersonatorId", impersonatorId)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                _config["JWT:Secret"] ?? throw new InvalidOperationException("JWT Secret not configured")));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(2), // Shorter expiry for impersonation
                SigningCredentials = creds,
                Issuer = _config["JWT:Issuer"],
                Audience = _config["JWT:Audience"]
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}
