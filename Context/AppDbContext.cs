using Microsoft.EntityFrameworkCore;
using Practica_moneyTransac.Entities;

namespace Practica_moneyTransac.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
    {
    }

    public DbSet<UserEntity> User { get; set; }
    public DbSet<ServiceEntity> Service{ get; set; }
    public DbSet<TransactionEntity> Transaction { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UserEntity>
            (e => 
            {
                e.HasKey("UserId");
                e.Property("UserId").ValueGeneratedOnAdd();
            });

        modelBuilder.Entity<ServiceEntity>
            (e =>
            {
                e.HasKey("ServiceId");
                e.Property("ServiceId").ValueGeneratedOnAdd();

                e.HasOne(u => u.User).WithMany(s => s.Services).HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            });

        modelBuilder.Entity<TransactionEntity>
            (e =>
            {
                e.HasKey("TransactionId");
                e.Property("TransactionId").ValueGeneratedOnAdd();
                e.Property("Date").HasColumnType("date");
                e.Property("TotalAmount").HasColumnType("decimal(10,2)");

                e.HasOne(u => u.User).WithMany(s => s.Transactions).HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(u => u.Service).WithMany().HasForeignKey(x => x.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);
            });
    }
}
