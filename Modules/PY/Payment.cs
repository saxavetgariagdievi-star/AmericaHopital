using System.ComponentModel.DataAnnotations;
using MedicalServicePlatform.Modules.Base;
using MedicalServicePlatform.Modules.IN;
using MedicalServicePlatform.Modules.PM;

namespace MedicalServicePlatform.Modules.PY
{
    public class Payment : BaseEntity
    {
        [Required(ErrorMessage = "Amount is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "InvoiceId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid InvoiceId")]
        public int InvoiceId { get; set; }

        public Invoice? Invoice { get; set; }

        [Required(ErrorMessage = "Payment date is required")]
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        [Required(ErrorMessage = "Payment method is required")]
        public PaymentMethod Method { get; set; }

        [Required(ErrorMessage = "Payment status is required")]
        public PaymentStatus Status { get; set; }

        [StringLength(100, ErrorMessage = "Transaction code cannot exceed 100 characters")]
        public string? TransactionCode { get; set; }
    }
}