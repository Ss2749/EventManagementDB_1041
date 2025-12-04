using System.ComponentModel.DataAnnotations;

namespace EventManagementSystem.Entity
{
    public class _1041_Attendee
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public int Capacity { get; set; }
        public bool HasParking { get; set; }
        public string? ContactEmail { get; set; }
    }
}
