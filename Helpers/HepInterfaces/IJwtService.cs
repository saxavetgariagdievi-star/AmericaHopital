using MedicalServicePlatform.Modules.USRol;

namespace MedicalServicePlatform.Helpers.HepInterfaces
{
    public interface IJwtService
    {
        Task<string> GenerateToken(int userId, string userName, string email, UserRole role);
    }
}