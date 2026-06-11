using System.ComponentModel.DataAnnotations;
using MedicalServicePlatform.Modules.PM;

namespace MedicalServicePlatform.DTOs.PaymentDtos
{
    public class UpdatePaymentDto
    {
        [Required]
        [Range(0.01, 1000000, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }
        [Required]
        [EnumDataType(typeof(PaymentMethod), ErrorMessage = "Invalid payment method")]
        public PaymentMethod Method { get; set; }
    }
}