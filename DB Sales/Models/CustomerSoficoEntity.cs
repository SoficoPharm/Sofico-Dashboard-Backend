using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBSales.Models
{
    [Table("SoficoCosmetics")]
    public class SoficoCosmeticsEntity
    {
        [Key]
        [Column("Customer", TypeName = "nvarchar(510)")]
        public string Customer { get; set; } = null!;

        [Column("Name", TypeName = "nvarchar(510)")]
        public string? Name { get; set; }

        [Column("Distribution Channel", TypeName = "nvarchar(510)")]
        public string? DistributionChannel { get; set; }
    }
}
