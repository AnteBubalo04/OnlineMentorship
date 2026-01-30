using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace WebApp.Services
{
    public static class JwtHelper
    {
        public static IEnumerable<Claim> ExtractClaims(string jwt)
        {
            var handler = new JwtSecurityTokenHandler();
            var token = handler.ReadJwtToken(jwt);
            return token.Claims;
        }

        public static string? GetRole(string jwt)
            => ExtractClaims(jwt).FirstOrDefault(c => c.Type.EndsWith("/role") || c.Type == ClaimTypes.Role)?.Value;

        public static string? GetEmail(string jwt)
            => ExtractClaims(jwt).FirstOrDefault(c => c.Type.EndsWith("/name") || c.Type == ClaimTypes.Name)?.Value;

        public static string? GetId(string jwt)
            => ExtractClaims(jwt).FirstOrDefault(c => c.Type == "id" || c.Type.EndsWith("/nameidentifier"))?.Value;
    }
}
