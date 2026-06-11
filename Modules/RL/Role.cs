using MedicalServicePlatform.Modules.Base;
using MedicalServicePlatform.Modules.Us;

namespace MedicalServicePlatform.Modules.RL
{
    public class Role : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public ICollection<User> Users { get; set; } = new List<User>();

    }
}