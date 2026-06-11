using MedicalServicePlatform.DTOs.PaymentDtos;
using MedicalServicePlatform.Modules.PM;

namespace MedicalServicePlatform.Interfaces
{
    public interface IPaymentService
    {
        // 📥 GET
        Task<List<PaymentDto>> GetAllAsync();
        Task<PaymentDto?> GetByIdAsync(int id);

        // ➕ CREATE
        Task<PaymentDto> CreateAsync(CreatePaymentDto dto);

        // ✏️ UPDATE
        Task<PaymentDto?> UpdateAsync(int id, UpdatePaymentDto dto);

        // ❌ DELETE
        Task<bool> DeleteAsync(int id);

        // 🧠 BUSINESS LOGIC
        Task<List<PaymentDto>> GetByInvoiceIdAsync(int invoiceId);

        Task<decimal> GetTotalPaidAsync(int invoiceId);

        Task<bool> ProcessPaymentAsync(int invoiceId, decimal amount, PaymentMethod method);

        Task<bool> ExistsAsync(int id);
    }
}