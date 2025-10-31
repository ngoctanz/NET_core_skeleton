using aspiCore.Dtos.Auth;
using aspiCore.Model;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace aspiCore.Services
{
    public class JwtService
    {
        private readonly JwtOptions _jwtOption;
        public JwtService(IOptions<JwtOptions> jwtOption)
        {
            _jwtOption = jwtOption.Value;
        }

        public string GenerateAccessToken(string userId, string username, List<Role> roles)
        {

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, userId),
                new Claim(JwtRegisteredClaimNames.UniqueName, username)
            };
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r.NameRole)));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOption.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(_jwtOption.AccessTokenExpiryMinutes),
                Issuer = _jwtOption.Issuer,
                Audience = _jwtOption.Audience,
                SigningCredentials = creds
            };

            var handle = new JsonWebTokenHandler();
            return handle.CreateToken(tokenDescriptor);
        }

        public (string RefreshToken, DateTime ExpiresAt) GenerateRefreshToken()
        {
            var refreshToken = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
            var expiresAt = DateTime.UtcNow.AddDays(_jwtOption.RefreshTokenExpiryDays);
            return (refreshToken, expiresAt);
        }
    }
}
