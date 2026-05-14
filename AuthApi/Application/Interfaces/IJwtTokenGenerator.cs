using AuthApi.Domain.Entities;

namespace AuthApi.Application.Interfaces;

public interface IJwtTokenGenerator
{
    (string Token, DateTime Expiration) GenerateToken(ApplicationUser user, IList<string> roles);
}
