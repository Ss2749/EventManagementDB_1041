using System.ComponentModel.DataAnnotations;

namespace EventManagementSystem.Entity
{
    public class _1041_Event
    {
        [Key]
        public int Id { get; set; }
        public string FullName { get; set; }
        public string? Email { get; set; }
        public int EventId { get; set; }
        public bool IsCheckedIn { get; set; }
    }
}
