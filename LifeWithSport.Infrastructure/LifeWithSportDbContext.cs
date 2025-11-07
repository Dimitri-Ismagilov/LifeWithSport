using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using LifeWithSport.Core.Models;

namespace LifeWithSport.Infrastructure;

public class LifeWithSportDbContext : IdentityDbContext
{
    public LifeWithSportDbContext(DbContextOptions<LifeWithSportDbContext> options)
        : base(options)
    {
    }

    // DbSets
    public DbSet<Club> Clubs { get; set; }
    public DbSet<Sport> Sports { get; set; }
    public DbSet<AgeGroup> AgeGroups { get; set; }
    public DbSet<Team> Teams { get; set; }
    public DbSet<Person> Persons { get; set; }
    public DbSet<GuardianChild> GuardianChildren { get; set; }
    public DbSet<PersonTeam> PersonTeams { get; set; }
    public DbSet<Membership> Memberships { get; set; }
    public DbSet<Facility> Facilities { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<Callout> Callouts { get; set; }
    public DbSet<Attendance> Attendances { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure composite keys
        modelBuilder.Entity<GuardianChild>()
            .HasKey(gc => new { gc.GuardianId, gc.ChildId });

        modelBuilder.Entity<PersonTeam>()
            .HasKey(pt => new { pt.PersonId, pt.TeamId });

        // Configure enum conversions
        modelBuilder.Entity<Person>()
            .Property(p => p.Role)
            .HasConversion<string>();

        modelBuilder.Entity<Membership>()
            .Property(m => m.PaymentStatus)
            .HasConversion<string>();

        modelBuilder.Entity<Attendance>()
            .Property(a => a.Status)
            .HasConversion<string>();

        // Configure relationships
        modelBuilder.Entity<Sport>()
            .HasOne(s => s.Club)
            .WithMany(c => c.Sports)
            .HasForeignKey(s => s.ClubId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AgeGroup>()
            .HasOne(ag => ag.Sport)
            .WithMany(s => s.AgeGroups)
            .HasForeignKey(ag => ag.SportId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Team>()
            .HasOne(t => t.AgeGroup)
            .WithMany(ag => ag.Teams)
            .HasForeignKey(t => t.AgeGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GuardianChild>()
            .HasOne(gc => gc.Guardian)
            .WithMany(p => p.GuardianChildren)
            .HasForeignKey(gc => gc.GuardianId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GuardianChild>()
            .HasOne(gc => gc.Child)
            .WithMany(p => p.GuardianOf)
            .HasForeignKey(gc => gc.ChildId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PersonTeam>()
            .HasOne(pt => pt.Person)
            .WithMany(p => p.PersonTeams)
            .HasForeignKey(pt => pt.PersonId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PersonTeam>()
            .HasOne(pt => pt.Team)
            .WithMany(t => t.PersonTeams)
            .HasForeignKey(pt => pt.TeamId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Membership>()
            .HasOne(m => m.Person)
            .WithMany()
            .HasForeignKey(m => m.PersonId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Membership>()
            .HasOne(m => m.Club)
            .WithMany()
            .HasForeignKey(m => m.ClubId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Facility)
            .WithMany(f => f.Bookings)
            .HasForeignKey(b => b.FacilityId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Team)
            .WithMany(t => t.Bookings)
            .HasForeignKey(b => b.TeamId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Booking>()
            .HasOne(b => b.CreatedBy)
            .WithMany()
            .HasForeignKey(b => b.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Callout>()
            .HasOne(c => c.Booking)
            .WithMany(b => b.Callouts)
            .HasForeignKey(c => c.BookingId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Attendance>()
            .HasOne(a => a.Callout)
            .WithMany(c => c.Attendances)
            .HasForeignKey(a => a.CalloutId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Attendance>()
            .HasOne(a => a.Person)
            .WithMany()
            .HasForeignKey(a => a.PersonId)
            .OnDelete(DeleteBehavior.Restrict);

        // Configure required fields
        modelBuilder.Entity<Club>()
            .Property(c => c.Name)
            .IsRequired();

        modelBuilder.Entity<Sport>()
            .Property(s => s.Name)
            .IsRequired();

        modelBuilder.Entity<AgeGroup>()
            .Property(ag => ag.Code)
            .IsRequired();

        modelBuilder.Entity<Team>()
            .Property(t => t.Name)
            .IsRequired();

        modelBuilder.Entity<Person>()
            .Property(p => p.FirstName)
            .IsRequired();

        modelBuilder.Entity<Person>()
            .Property(p => p.LastName)
            .IsRequired();

        modelBuilder.Entity<Facility>()
            .Property(f => f.Name)
            .IsRequired();
    }
}