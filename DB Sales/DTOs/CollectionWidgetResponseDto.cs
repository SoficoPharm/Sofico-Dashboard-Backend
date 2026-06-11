namespace DBSales.DTOs
{
    public class CollectionWidgetResponseDto
    {
        public decimal Total { get; set; }

        public decimal Details { get; set; }
        public decimal CashDiscounts { get; set; }

        public DistributionDto Cash { get; set; } = new();
        public DistributionDto Check { get; set; } = new();
        public DistributionDto Transfer { get; set; } = new();
    }

    public class DistributionDto
    {
        public decimal Total { get; set; }
        public List<ChannelDto> Channels { get; set; } = new();
    }

    public class ChannelDto
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Value { get; set; }
    }
}