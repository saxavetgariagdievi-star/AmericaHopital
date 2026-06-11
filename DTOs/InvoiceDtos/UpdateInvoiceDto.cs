using System.ComponentModel.DataAnnotations;

namespace MedicalServicePlatform.DTOs.InvoiceDtos
{
    public class UpdateInvoiceDto
    {
        [Required]
        [Range(0.01, 1000000, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }
    }
}