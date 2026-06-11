using AutoMapper;
using MedicalServicePlatform.DTOs.PaymentDtos;
using MedicalServicePlatform.Interfaces;
using MedicalServicePlatform.Modules.IN;
using MedicalServicePlatform.Modules.PM;
using MedicalServicePlatform.Modules.PY;
using MedicalServicePlatform.UnitOfWorks;
using Microsoft.EntityFrameworkCore;

namespace MedicalServicePlatform.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public PaymentService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        // 📥 GET ALL
        public async Task<List<PaymentDto>> GetAllAsync()
        {
            var data = await _uow.Query<Payment>()
                .AsNoTracking()
                .ToListAsync();

            return _mapper.Map<List<PaymentDto>>(data);
        }

        // 📥 GET BY ID
        public async Task<PaymentDto?> GetByIdAsync(int id)
        {
            var data = await _uow.Query<Payment>()
                .FirstOrDefaultAsync(x => x.Id == id);

            return data == null ? null : _mapper.Map<PaymentDto>(data);
        }

        // ➕ CREATE
        public async Task<PaymentDto> CreateAsync(CreatePaymentDto dto)
        {
            var invoice = await _uow.Query<Invoice>()
                .FirstOrDefaultAsync(x => x.Id == dto.InvoiceId);

            if (invoice == null)
                throw new Exception("Invoice not found");

            var payment = new Payment
            {
                Amount = dto.Amount,
                InvoiceId = dto.InvoiceId,
                Method = dto.Method,
                Status = PaymentStatus.Paid,
                PaymentDate = DateTime.UtcNow
            };

            await _uow.Payments.AddAsync(payment);
            await _uow.SaveAsync();

            await UpdateInvoiceStatus(dto.InvoiceId);

            return _mapper.Map<PaymentDto>(payment);
        }

        // ✏️ UPDATE
        public async Task<PaymentDto?> UpdateAsync(int id, UpdatePaymentDto dto)
        {
            var payment = await _uow.Query<Payment>()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (payment == null)
                return null;

            payment.Amount = dto.Amount;
            payment.Method = dto.Method;

            _uow.Payments.Update(payment);
            await _uow.SaveAsync();

            await UpdateInvoiceStatus(payment.InvoiceId);

            return _mapper.Map<PaymentDto>(payment);
        }

        // ❌ DELETE
        public async Task<bool> DeleteAsync(int id)
        {
            var payment = await _uow.Query<Payment>()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (payment == null)
                return false;

            _uow.Payments.Delete(payment);
            await _uow.SaveAsync();

            await UpdateInvoiceStatus(payment.InvoiceId);

            return true;
        }

        // 📊 BY INVOICE
        public async Task<List<PaymentDto>> GetByInvoiceIdAsync(int invoiceId)
        {
            var data = await _uow.Query<Payment>()
                .Where(x => x.InvoiceId == invoiceId)
                .AsNoTracking()
                .ToListAsync();

            return _mapper.Map<List<PaymentDto>>(data);
        }

        // 💰 TOTAL PAID
        public async Task<decimal> GetTotalPaidAsync(int invoiceId)
        {
            return await _uow.Query<Payment>()
                .Where(x => x.InvoiceId == invoiceId && x.Status == PaymentStatus.Paid)
                .SumAsync(x => x.Amount);
        }

        // 💳 PROCESS PAYMENT
        public async Task<bool> ProcessPaymentAsync(int invoiceId, decimal amount, PaymentMethod method)
        {
            var invoice = await _uow.Query<Invoice>()
                .FirstOrDefaultAsync(x => x.Id == invoiceId);

            if (invoice == null)
                return false;

            var payment = new Payment
            {
                InvoiceId = invoiceId,
                Amount = amount,
                Method = method,
                Status = PaymentStatus.Paid,
                PaymentDate = DateTime.UtcNow
            };

            await _uow.Payments.AddAsync(payment);
            await _uow.SaveAsync();

            await UpdateInvoiceStatus(invoiceId);

            return true;
        }

        // 🧠 INVOICE UPDATE LOGIC
        private async Task UpdateInvoiceStatus(int invoiceId)
        {
            var invoice = await _uow.Query<Invoice>()
                .Include(x => x.Payments)
                .FirstOrDefaultAsync(x => x.Id == invoiceId);

            if (invoice == null)
                return;

            var totalPaid = invoice.Payments?
                .Where(x => x.Status == PaymentStatus.Paid)
                .Sum(x => x.Amount) ?? 0;

            invoice.IsPaid = totalPaid >= invoice.Amount;

            _uow.Invoices.Update(invoice);
            await _uow.SaveAsync();
        }

        // 🔎 EXISTS
        public async Task<bool> ExistsAsync(int id)
        {
            return await _uow.Query<Payment>()
                .AnyAsync(x => x.Id == id);
        }
    }
}