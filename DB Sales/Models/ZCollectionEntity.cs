using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DBSales.Models
{
    [Keyless]
    [Table("z_collection")]
    public class ZCollectionEntity
    {
        public decimal? AMOUNT_IN_BALANCE_TRANSACTION { get; set; }

        public long? DOCUMENT_NUMBER { get; set; }

        public DateTime? DOCUMENT_DATE_IN_DOCUMENT { get; set; }
        public DateTime? POSTING_DATE_IN_THE_DOCUMENT { get; set; }
        public DateTime? NET_DUE_DATE { get; set; }

        public string? PLANT { get; set; }
        public string? PLANT_NAME { get; set; }

        public int? GL_ACCOUNT_NUMBER { get; set; }
        public string? GL_ACCOUNT_NAME { get; set; }

        public string? PROFIT_CENTER_CODE { get; set; }
        public string? PROFIT_CENTER_NAME { get; set; }

        public int? DISTR_CHANNEL_CODE { get; set; }
        public string? DISTR_CHANNEL { get; set; }

        public long? OFFSETTING_ACCOUNT_NUMBER { get; set; }

        public string? CUSTOMER_NUMBER_NAME { get; set; }
        public string? SALES_OFFICE { get; set; }
        public string? DIVISION { get; set; }

        public string? DOCUMENT_TAYPE { get; set; }

        public string? DOCDISCPTIONSENG { get; set; }
        public string? DOCDISCPTIONSAR { get; set; }

        public string? USERNAME { get; set; }
        public string? ASSIGNMENT { get; set; }
        public string? SGTXT { get; set; }

        public string? SEGMENT { get; set; }

        public long? AUGBL { get; set; }

        public string? COLTYPE { get; set; }
    }
}