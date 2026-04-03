using System.ComponentModel.DataAnnotations;

namespace FinanceDashboardBackend.Models
{
    public class FinancialRecord
    {
        public int Id { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        [Required]
        public string Type { get; set; } = string.Empty; 

        [Required]
        [MaxLength(100)]
        public string Category { get; set; } = string.Empty;

        [Required]
        public DateTime Date { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }

        public bool IsDeleted { get; set; } = false;

        public int CreatedByUserId { get; set; }
        public User? CreatedByUser { get; set; }
    }
}