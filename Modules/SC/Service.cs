using MedicalServicePlatform.Modules.Base;

namespace MedicalServicePlatform.Modules.SC
{
    public class Service : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        // Qısa açıqlama (məs: Dermatologiya nədir)
        public string Description { get; set; } = string.Empty;

        // Icon və ya şəkil (frontend üçün)
        public string ImageUrl { get; set; } = string.Empty;

        // Aktiv/passiv status
        public bool IsActive { get; set; } = true;

        // Sıralama (frontend-də order üçün)
        public int Order { get; set; }

        // Parent service (hierarchy üçün)
        public int? ParentId { get; set; }
        public Service? Parent { get; set; }

        // Alt servicelər (məs: Dermatologiya -> Estetik, Klinik və s.)
        public ICollection<Service> Children { get; set; } = new List<Service>();
    }
}