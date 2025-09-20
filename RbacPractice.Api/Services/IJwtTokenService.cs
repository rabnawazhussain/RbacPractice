using RbacPractice.Api.Domain;

namespace RbacPractice.Api.Services
{
    public interface IJwtTokenService
    {
        Task<string> GenerateTokenAsync(UserId userId, string email);
    }
}
