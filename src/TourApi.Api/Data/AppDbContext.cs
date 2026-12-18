using Microsoft.EntityFrameworkCore;
using TourApi.Api.Data.Entities;

namespace TourApi.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Tour> Tours => Set<Tour>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Request> Requests => Set<Request>();
    public DbSet<ActionHistory> ActionHistories => Set<ActionHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Связи Request -> Client/Tour/Employee
        modelBuilder.Entity<Request>()
            .HasOne(r => r.Client)
            .WithMany(c => c.Requests)
            .HasForeignKey(r => r.ClientId);

        modelBuilder.Entity<Request>()
            .HasOne(r => r.Tour)
            .WithMany(t => t.Requests)
            .HasForeignKey(r => r.TourId);

        modelBuilder.Entity<Request>()
            .HasOne(r => r.Employee)
            .WithMany(e => e.Requests)
            .HasForeignKey(r => r.EmployeeId);

        // Автогенерация created_at на стороне БД
        modelBuilder.Entity<Client>()
            .Property(c => c.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        modelBuilder.Entity<Request>()
            .Property(r => r.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        modelBuilder.Entity<ActionHistory>()
            .Property(a => a.ActionDate)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        base.OnModelCreating(modelBuilder);
    }
}