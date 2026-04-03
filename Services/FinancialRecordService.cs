using FinanceDashboardBackend.Data;
using FinanceDashboardBackend.DTOs.FinancialRecords;
using FinanceDashboardBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanceDashboardBackend.Services
{
    public class FinancialRecordService
    {
        private readonly AppDbContext _context;

        public FinancialRecordService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<FinancialRecord> CreateAsync(CreateFinancialRecordDto dto, int userId)
        {
            if (dto.Type.ToLower() != "income" && dto.Type.ToLower() != "expense")
                throw new Exception("Type must be either 'income' or 'expense'.");

            var record = new FinancialRecord
            {
                Amount = dto.Amount,
                Type = dto.Type,
                Category = dto.Category,
                Date = dto.Date,
                Notes = dto.Notes,
                CreatedByUserId = userId
            };

            _context.FinancialRecords.Add(record);
            await _context.SaveChangesAsync();
            return record;
        }

        public async Task<List<FinancialRecord>> GetAllAsync(string? type, string? category, DateTime? fromDate, DateTime? toDate)
        {
            var query = _context.FinancialRecords
                .Where(x => !x.IsDeleted)
                .AsQueryable();

            if (!string.IsNullOrEmpty(type))
                query = query.Where(x => x.Type.ToLower() == type.ToLower());

            if (!string.IsNullOrEmpty(category))
                query = query.Where(x => x.Category.ToLower() == category.ToLower());

            if (fromDate.HasValue)
                query = query.Where(x => x.Date >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(x => x.Date <= toDate.Value);

            return await query.OrderByDescending(x => x.Date).ToListAsync();
        }

        public async Task<string> UpdateAsync(int id, UpdateFinancialRecordDto dto)
        {
            var record = await _context.FinancialRecords.FindAsync(id);
            if (record == null || record.IsDeleted)
                throw new Exception("Record not found.");

            record.Amount = dto.Amount;
            record.Type = dto.Type;
            record.Category = dto.Category;
            record.Date = dto.Date;
            record.Notes = dto.Notes;

            await _context.SaveChangesAsync();
            return "Record updated successfully.";
        }

        public async Task<string> DeleteAsync(int id)
        {
            var record = await _context.FinancialRecords.FindAsync(id);
            if (record == null || record.IsDeleted)
                throw new Exception("Record not found.");

            record.IsDeleted = true;
            await _context.SaveChangesAsync();

            return "Record deleted successfully.";
        }
    }
}