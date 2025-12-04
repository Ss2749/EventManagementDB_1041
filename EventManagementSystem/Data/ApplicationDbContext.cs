using EventManagementSystem.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EventManagementSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        // Constructor
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Your DbSet(s)
        public DbSet<_1041_Event> _1041_Events { get; set; }
        public DbSet<_1041_Venue> _1041_Venue { get; set; }
        public DbSet<_1041_Attendee> _1041_Attendees { get; set; }
    }
}
