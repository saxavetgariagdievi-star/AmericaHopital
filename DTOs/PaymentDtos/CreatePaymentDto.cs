using System.ComponentModel.DataAnnotations;
using MedicalServicePlatform.Modules.PM;

namespace MedicalServicePlatform.DTOs.PaymentDtos
{
    public class CreatePaymentDto
    {

        [Required]
        [Range(0.01, 1000000, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "InvoiceId must be valid")]
        public int InvoiceId { get; set; }
        [Required]
        [EnumDataType(typeof(PaymentMethod), ErrorMessage = "Invalid payment method")]
        public PaymentMethod Method { get; set; }
    }
}