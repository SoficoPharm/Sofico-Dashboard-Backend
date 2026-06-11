namespace DBSales.DTOs
{
    public class TargetAggDto
    {
        public decimal MonthTarget { get; set; }   // SUM(Target)
        public decimal DayTarget { get; set; }     // SUM(Target * Pres)
    }
}
