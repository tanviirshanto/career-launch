using System.Threading.Tasks;
using JobPortal.Application.DTOs.Auth;
using JobPortal.Domain.Entities;

namespace JobPortal.Application.Interfaces
{
    public interface IAuthService
    {
        Task<(AuthResponseDto Data, string Token)> RegisterAsync(RegisterDto dto);
        Task<(AuthResponseDto Data, string Token)> LoginAsync(LoginDto dto);
        Task<object?> GetMeAsync(Guid userId, string role); 
    }
}
