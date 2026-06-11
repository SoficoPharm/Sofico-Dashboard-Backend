using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBSales.Models
{
    [Table("Calendar2026")]
    public class Calendar2026Entity
    {
        [Key]
        [Column(TypeName = "date")]
        public DateTime FullDate { get; set; }

        public int MonthNumber { get; set; }
        public string? MonthName { get; set; }
        public int? DayNumber { get; set; }
        public int? WeekNumber { get; set; }
        public int? WeekOfMonth { get; set; }
        public string? DayName { get; set; }
        public int? DayOfWeekNumber { get; set; }
        public int? QuarterNumber { get; set; }
        public bool? IsWeekend { get; set; }
        public bool? IsHoliday { get; set; }

        public string? Pres { get; set; }
        public int YearNumber { get; set; }
    }
}
