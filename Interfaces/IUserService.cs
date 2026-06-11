using MedicalServicePlatform.DTOs.UserDtos;

namespace MedicalServicePlatform.Interfaces
{
    public interface IUserService
    {
        Task<bool> RegisterAsync(RegisterUserDto dto);
        Task<string?> LoginAsync(LoginUserDto dto);
        Task<MeDto?> GetMeAsync(int userId);
    }
}