using System.ComponentModel.DataAnnotations;

namespace FinanceDashboardBackend.DTOs.FinancialRecords
{
    public class UpdateFinancialRecordDto
    {
        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        [Required]
        public string Type { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = string.Empty;

        [Required]
        public DateTime Date { get; set; }

        public string? Notes { get; set; }
    }
}