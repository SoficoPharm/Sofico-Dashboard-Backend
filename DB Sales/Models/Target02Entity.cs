using System.ComponentModel.DataAnnotations.Schema;

namespace DBSales.Models
{
    [Table("Target02")]
    public class Target02Entity
    {
        public string? Month { get; set; }

        [Column("Pers#No#")]
        public string? PersNo { get; set; }

        public string? Customer { get; set; }

        [Column("SOrg#")]
        public string? SOrg { get; set; }

        public string? DChl { get; set; }

        [Column("SOff#")]
        public string? SOff { get; set; }

        public decimal? Target { get; set; }

        public string? MONTHT { get; set; }
        public string? YEAR { get; set; }

        // موجود عندك computed بالفعل
        public int? MonthInt { get; set; }
    }
}
