using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;


namespace WebApplication1
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<MedicationReminder> MedicationReminders { get; set; }
        public DbSet<OfficeTask> OfficeTasks { get; set; }
        public DbSet<TransportRequest> TransportRequests { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }
    }
}


