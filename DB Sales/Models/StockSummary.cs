using System.ComponentModel.DataAnnotations.Schema;

namespace DBSales.Models
{
    [Table("Stock_Summary")]
    public class StockSummary
    {
        [Column("TOTAL_STOCK")]
        public decimal? TOTAL_STOCK { get; set; }

        [Column("NORMAL")]
        public decimal? NORMAL { get; set; }

        [Column("EXPIRED")]
        public decimal? EXPIRED { get; set; }

        [Column("RETAIL")]
        public decimal? RETAIL { get; set; }

        [Column("HOSPITAL")]
        public decimal? HOSPITAL { get; set; }

        [Column("COSMETICS")]
        public decimal? COSMETICS { get; set; }

        [Column("SD")]
        public decimal? SD { get; set; }

        [Column("TENDER")]
        public decimal? TENDER { get; set; }

        [Column("MAIN_STORE")]
        public decimal? MAIN_STORE { get; set; }

        [Column("RAW_MATERIAL")]
        public decimal? RAW_MATERIAL { get; set; }

        [Column("EXPIRED_STORE")]
        public decimal? EXPIRED_STORE { get; set; }

        [Column("TRANS_STORE")]
        public decimal? TRANS_STORE { get; set; }

        [Column("CONS_STORE")]
        public decimal? CONS_STORE { get; set; }

        [Column("MONTH_NO")]
        public int MONTH_NO { get; set; }

        [Column("YEAR_NO")]
        public int YEAR_NO { get; set; }
    }
}