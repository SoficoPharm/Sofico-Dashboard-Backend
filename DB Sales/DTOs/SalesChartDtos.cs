namespace DBSales.DTOs
{
    public class SalesChartResponseDto
    {
        public bool Success { get; set; }

        public string Period { get; set; } = "daily";
        public int? Year { get; set; }
        public string? Date { get; set; }

        public string? FilterMode { get; set; }
        public int? Month { get; set; }
        public string? FromDate { get; set; }
        public string? ToDate { get; set; }

        public string? BranchCode { get; set; }

        public List<SalesChartPointDto> Data { get; set; } = new();
    }

    public class SalesChartPointDto
    {
        public string Date { get; set; } = string.Empty;
        public decimal? Sales { get; set; }
        public decimal? Target { get; set; }
    }

    public class SalesChartTargetRowDto
    {
        public DateTime PointDate { get; set; }
        public decimal Target { get; set; }
    }

    public class SalesChartMonthTargetRowDto
    {
        public DateTime PointDate { get; set; }
        public decimal Target { get; set; }
    }
}