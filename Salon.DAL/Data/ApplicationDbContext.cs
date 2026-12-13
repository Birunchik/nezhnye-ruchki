using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Salon.Data;

public class ApplicationUser : IdentityUser { }

public class Appointment
{
    public int Id { get; set; }
    public required string Owner { get; set; }
    public int Service { get; set; }
    public DateTime? Slot { get; set; }
}

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Appointment> Appointments => Set<Appointment>();
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Appointment>().HasIndex(a => a.Slot).IsUnique();
    }
}
