using Domain.Entities;

namespace AuthService.Interfaces
{
    public interface ITokenProvider
    {
        Task<string> GenerateTokenAsync(Employee user);
        Task<Guid> GetIdFromJwtTokenAsync(string  jwtToken);
        Task<bool> CheckExpireJwtTokenAsync(string jwtToken);

        
    }
}
