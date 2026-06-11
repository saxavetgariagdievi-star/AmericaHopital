using MedicalServicePlatform.DTOs.InvoiceDtos;

namespace MedicalServicePlatform.Interfaces
{
    public interface IInvoiceService
    {
        // 📥 GET
        Task<List<InvoiceDto>> GetAllAsync();
        Task<InvoiceDto?> GetByIdAsync(int id);

        // ➕ CREATE
        Task<InvoiceDto> CreateAsync(CreateInvoiceDto dto);

        // ✏️ UPDATE
        Task<InvoiceDto?> UpdateAsync(int id, UpdateInvoiceDto dto);

        // ❌ DELETE
        Task<bool> DeleteAsync(int id);

        // 🧠 BUSINESS LOGIC
        Task<List<InvoiceDto>> GetByPatientIdAsync(int patientId);

        Task<decimal> GetTotalAmountByPatientAsync(int patientId);

        Task<bool> MarkAsPaidAsync(int invoiceId);

        Task<bool> ExistsAsync(int id);
    }
}