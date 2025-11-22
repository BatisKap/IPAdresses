using IPAdresses.Application.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace IPAdresses.Application.Database
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
        {
        }
        public DbSet<Country> Countries { get; set; }
        public DbSet<IPAddress> IPAddresses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Country>()
            .HasKey(c => c.Id);

            modelBuilder.Entity<Country>()
                .Property(c => c.Id)
                .UseIdentityColumn();  // IDENTITY(1,1)

            modelBuilder.Entity<Country>()
                .Property(c => c.Name)
                .HasMaxLength(50)
                .IsRequired();

            modelBuilder.Entity<Country>()
                .Property(c => c.TwoLetterCode)
                .HasColumnType("char(2)")
                .IsRequired();

            modelBuilder.Entity<Country>()
                .Property(c => c.ThreeLetterCode)
                .HasColumnType("char(3)")
                .IsRequired();

            modelBuilder.Entity<Country>()
                .Property(c => c.CreatedAt)
                .HasColumnType("datetime2(7)")
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");  // Default value

            modelBuilder.Entity<IPAddress>()
                .HasKey(ip => ip.Id);

            modelBuilder.Entity<IPAddress>()
                .Property(ip => ip.Id)
                .UseIdentityColumn();  // IDENTITY(1,1)

            modelBuilder.Entity<IPAddress>()
                .Property(ip => ip.CountryId)
                .IsRequired();

            modelBuilder.Entity<IPAddress>()
                .Property(ip => ip.IP)
                .HasMaxLength(15)
                .IsRequired();

            modelBuilder.Entity<IPAddress>()
                .Property(ip => ip.CreatedAt)
                .HasColumnType("datetime2(7)")
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");  // Default value

            modelBuilder.Entity<IPAddress>()
                .Property(ip => ip.UpdatedAt)
                .HasColumnType("datetime2(7)")
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");  // Default value

            // Add unique non-clustered index on IP column
            modelBuilder.Entity<IPAddress>()
                .HasIndex(ip => ip.IP)
                .IsUnique()
                .HasDatabaseName("IX_IPAddresses")
                .HasFillFactor(95);

            // Define foreign key relationship with Country
            modelBuilder.Entity<IPAddress>()
                .HasOne(ip => ip.Country)
                .WithMany(c => c.IPAddresses)
                .HasForeignKey(ip => ip.CountryId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_IPAddresses_Countries");
        }
    }
}
