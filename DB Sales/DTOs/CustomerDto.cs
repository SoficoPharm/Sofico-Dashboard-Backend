namespace DBSales.DTOs
{
    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public string? CustomerCode { get; set; }
        public string? SearchTerm { get; set; }
        public string? Name { get; set; }
        public string? Name2 { get; set; }
        public decimal? CreditLimit { get; set; }
        public string? SalesOffice { get; set; }
        public string? DeliveringPlant { get; set; }
        public string? TransportationZone { get; set; }
        public string? Description { get; set; }
        public string? CustomerGroup { get; set; }
        public bool? BlockedInCreditManagement { get; set; }
        public string? ReasonForBlock { get; set; }
        public DateTime? LimitChangedOn { get; set; }
        public string? ShortDescription { get; set; }
        public string? CountryRegionKey { get; set; }
        public string? PostalCode { get; set; }
        public string? Street { get; set; }
        public string? Telephone1 { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? AccountGroup { get; set; }
        public string? SalesDistrict { get; set; }
        public string? CreditSegment { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string? CreatedBy { get; set; }
        public string? BillingBlockForSalesArea { get; set; }
        public string? PersonnelNumber { get; set; }
        public string? TaxNumber2 { get; set; }
        public string? FaxNumber { get; set; }
        public string? DistrictName { get; set; }
        public string? CreditSegmentName { get; set; }
        public string? SalesGroup { get; set; }
        public string? DistributionChannel { get; set; }
        public string? PaymentMethods { get; set; }
    }
}