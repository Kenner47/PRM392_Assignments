using DomainLayer.Entities;
using System.Security.Claims;

namespace DomainLayer.InterfaceJWT
{
    public interface IJWTService
    {
        string GenerateAccessToken(User user);
        string GenerateRefreshToken();
        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    }
}
