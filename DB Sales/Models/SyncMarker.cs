using System.ComponentModel.DataAnnotations;

namespace DBSales.Models
{
    public class SyncMarker
    {
        [Key]
        public int Id { get; set; }

        // مثال: "MONTHLY_MTD"
        [Required, MaxLength(50)]
        public string MarkerKey { get; set; } = null!;

        // بصيغة YYYY-MM-DD (اليوم اللي اتعمل فيه الماركر)
        public DateTime MarkerDate { get; set; }

        // امتى اتعمل
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // اختياري: تفاصيل/ملاحظات
        [MaxLength(200)]
        public string? Note { get; set; }
    }
}