using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ODataIntegration.Models
{
    [Table("Z_STOCK")]
    public class ZStockEntity
    {
        [Column("PLANT")]
        public string? Plant { get; set; }

        [Column("PLANT_NAME")]
        public string? PlantName { get; set; }

        [Column("STORGELOCATION")]
        public string? StorgeLocation { get; set; }

        [Column("STORENAME")]
        public string? StoreName { get; set; }

        [Column("MATNO")]
        public string? MatNo { get; set; }

        [Column("MATBF")]
        public string? MatBF { get; set; }

        [Column("MATNAME")]
        public string? MatName { get; set; }

        [Column("VENDORE")]
        public string? Vendore { get; set; }

        [Column("VENDNAME")]
        public string? VendName { get; set; }

        [Column("STUTS")]
        public string? Stuts { get; set; }

        [Column("BATCH")]
        public string? Batch { get; set; }

        [Column("EXPIRATION")]
        public DateTime? Expiration { get; set; }

        [Column("PRODECTDATE")]
        public DateTime? ProductDate { get; set; }

        [Column("QTY")]
        public decimal? Qty { get; set; }

        [Column("MPRICE")]
        public decimal? MPrice { get; set; }

        [Column("WAVRAGE")]
        public decimal? WAvrage { get; set; }

        [Column("SSTOCK")]
        public string? SStock { get; set; }

        [Column("STOCK_CHARACTERISTICS")]
        public string? StockCharacteristics { get; set; }

        [Column("VALUATION_TYPE")]
        public string? ValuationType { get; set; }

        [Column("STOCK_AGE")]
        public string? StockAge { get; set; }

        [Column("MONTH_NO")]
        public string? MonthNo { get; set; }

        [Column("YEAR_NO")]
        public string? YearNo { get; set; }
    }
}