using System.ComponentModel.DataAnnotations;
using MedicalServicePlatform.Modules.Base;
using MedicalServicePlatform.Modules.PT;
using MedicalServicePlatform.Modules.PY;

namespace MedicalServicePlatform.Modules.IN
{
    public class Invoice : BaseEntity
    {
        [Required(ErrorMessage = "Amount is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "PatientId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid PatientId")]
        public int PatientId { get; set; }

        public Patient? Patient { get; set; }

        // Business logic
        public bool IsPaid { get; set; } = false;

        [DataType(DataType.Date)]
        public DateTime? DueDate { get; set; }

        // 1 invoice → many payments
        public ICollection<Payment>? Payments { get; set; } = new List<Payment>();
    }
}