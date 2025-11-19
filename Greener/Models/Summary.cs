namespace Greener.Models
{
    public class Summary
    {
        public int Id { get; set; }
        public PeriodType PeriodType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public double TotalValue { get; set; }
        public ReadingType ReadingType { get; set; }
        public Device Device { get; set; }
        public int DeviceId { get; set; }
      
    }
    public enum PeriodType
    {
        Hourly,
        Daily,
        Weekly,
        Monthly,
        Quarterly,
        Yearly

    }
}
