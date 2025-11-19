namespace Greener.Models
{
    public class Reading
    {
        public int Id { get; set; }
        public DateTime Timestamp { get; set; }
        public double Value { get; set; }
        public string Unit { get; set; }
        public ReadingType ReadingType { get; set; }
        public Device Device { get; set; }
        public int DeviceId { get; set; }

    }
    public enum ReadingType
    {
        Temperature,
        Energy,
        Water
    }

}
