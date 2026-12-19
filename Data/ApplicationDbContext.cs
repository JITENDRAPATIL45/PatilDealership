using Microsoft.EntityFrameworkCore;
using PatilDealership.Models;

namespace PatilDealership.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Car> Cars { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<MeetingBooking> MeetingBookings { get; set; }
    }
}
