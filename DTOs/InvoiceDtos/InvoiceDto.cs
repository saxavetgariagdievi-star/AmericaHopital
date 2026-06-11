using System.ComponentModel.DataAnnotations;

namespace MedicalServicePlatform.DTOs.InvoiceDtos
{
    public class InvoiceDto
    {
        public int Id { get; set; }
        [Required]
        [Range(0.01, 1000000, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "PatientId must be valid")]
        public int PatientId { get; set; }
        public bool IsPaid { get; set; }
    }
}