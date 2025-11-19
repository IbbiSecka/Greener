namespace Greener.Models
{
    public class Organization
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<User> Users { get; set; }
        public ICollection<Device> Devices { get; set; }
    }
}
