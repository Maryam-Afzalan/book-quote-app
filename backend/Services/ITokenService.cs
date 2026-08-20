using BookQuoteApi.Models;

namespace BookQuoteApi.Services;

public interface ITokenService
{
    (string token, DateTime expiresAt) CreateToken(ApplicationUser user);
}
