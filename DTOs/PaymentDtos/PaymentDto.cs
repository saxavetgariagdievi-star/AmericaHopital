using System.ComponentModel.DataAnnotations;
using MedicalServicePlatform.Modules.PM;

namespace MedicalServicePlatform.DTOs.PaymentDtos
{
    public class PaymentDto
    {
        public int Id { get; set; }
        [Range(0.01, 1000000)]
        public decimal Amount { get; set; }
        [Range(1, int.MaxValue)]
        public int InvoiceId { get; set; }
        public DateTime PaymentDate { get; set; }
        [EnumDataType(typeof(PaymentStatus))]
        public PaymentStatus Status { get; set; }
        [EnumDataType(typeof(PaymentMethod))]
        public PaymentMethod Method { get; set; }
    }
}