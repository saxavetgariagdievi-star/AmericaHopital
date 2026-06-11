using AutoMapper;
using MedicalServicePlatform.DTOs.InvoiceDtos;
using MedicalServicePlatform.Interfaces;
using MedicalServicePlatform.Modules.IN;
using MedicalServicePlatform.UnitOfWorks;
using Microsoft.EntityFrameworkCore;

namespace MedicalServicePlatform.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public InvoiceService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        // 📥 GET ALL
        public async Task<List<InvoiceDto>> GetAllAsync()
        {
            var data = await _uow.Query<Invoice>()
                .AsNoTracking()
                .ToListAsync();

            return _mapper.Map<List<InvoiceDto>>(data);
        }

        // 📥 GET BY ID
        public async Task<InvoiceDto?> GetByIdAsync(int id)
        {
            var data = await _uow.Query<Invoice>()
                .FirstOrDefaultAsync(x => x.Id == id);

            return data == null ? null : _mapper.Map<InvoiceDto>(data);
        }

        // ➕ CREATE
        public async Task<InvoiceDto> CreateAsync(CreateInvoiceDto dto)
        {
            var invoice = new Invoice
            {
                Amount = dto.Amount,
                PatientId = dto.PatientId,
                IsPaid = false
            };

            await _uow.Invoices.AddAsync(invoice);
            await _uow.SaveAsync();

            return _mapper.Map<InvoiceDto>(invoice);
        }

        // ✏️ UPDATE
        public async Task<InvoiceDto?> UpdateAsync(int id, UpdateInvoiceDto dto)
        {
            var invoice = await _uow.Query<Invoice>()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (invoice == null)
                return null;

            invoice.Amount = dto.Amount;

            _uow.Invoices.Update(invoice);
            await _uow.SaveAsync();

            return _mapper.Map<InvoiceDto>(invoice);
        }

        // ❌ DELETE
        public async Task<bool> DeleteAsync(int id)
        {
            var invoice = await _uow.Query<Invoice>()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (invoice == null)
                return false;

            _uow.Invoices.Delete(invoice);
            await _uow.SaveAsync();

            return true;
        }

        // 🧠 GET BY PATIENT
        public async Task<List<InvoiceDto>> GetByPatientIdAsync(int patientId)
        {
            var data = await _uow.Query<Invoice>()
                .Where(x => x.PatientId == patientId)
                .AsNoTracking()
                .ToListAsync();

            return _mapper.Map<List<InvoiceDto>>(data);
        }

        // 💰 TOTAL AMOUNT
        public async Task<decimal> GetTotalAmountByPatientAsync(int patientId)
        {
            return await _uow.Query<Invoice>()
                .Where(x => x.PatientId == patientId)
                .SumAsync(x => x.Amount);
        }

        // ✅ MARK AS PAID
        public async Task<bool> MarkAsPaidAsync(int invoiceId)
        {
            var invoice = await _uow.Query<Invoice>()
                .Include(x => x.Payments)
                .FirstOrDefaultAsync(x => x.Id == invoiceId);

            if (invoice == null)
                return false;

            var totalPaid = invoice.Payments?
                .Sum(x => x.Amount) ?? 0;

            invoice.IsPaid = totalPaid >= invoice.Amount;

            _uow.Invoices.Update(invoice);
            await _uow.SaveAsync();

            return true;
        }

        // 🔎 EXISTS
        public async Task<bool> ExistsAsync(int id)
        {
            return await _uow.Query<Invoice>()
                .AnyAsync(x => x.Id == id);
        }
    }
}