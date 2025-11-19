namespace Greener.Models
{
    public class Device
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Location { get; set; }
        public bool IsActive { get; set; }
        public ICollection<Reading> Readings { get; set; }
        public Organization Organization { get; set; }
        public int OrganizationId { get; set; }

    }
}
