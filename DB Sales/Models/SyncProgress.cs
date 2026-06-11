using System;
using System.ComponentModel.DataAnnotations;

namespace DBSales.Models
{
    public class SyncProgress
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(100)]
        public string? BatchId { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        [MaxLength(50)]
        public string? Status { get; set; } // InProgress, Completed, Failed

        public int ProcessedRecords { get; set; }
        public int TotalRecords { get; set; }

        public string? ErrorMessage { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? CompletedAt { get; set; }
    }
}