using MedicalServicePlatform.Modules.Base;

namespace MedicalServicePlatform.Modules.Us
{
    public class RefreshToken : BaseEntity
    {
        public string? Token { get; set; }

        public DateTime Expires { get; set; }

        public bool IsRevoked { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }
    }
}