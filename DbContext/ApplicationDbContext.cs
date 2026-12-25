using Microsoft.EntityFrameworkCore;
using InventoryProduction.Models;

namespace InventoryProduction.DbContext
{
    public class ApplicationDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Component> Components { get; set; }
        public DbSet<Rack> Racks { get; set; }
        public DbSet<ComponentMPNLocation> ComponentMPNLocation { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectComponent> ProjectComponents { get; set; }
        public DbSet<ComponentMPN> ComponentMPNs { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ComponentMPNLocation>()
                .ToTable("ComponentMPNLocation");
            modelBuilder.Entity<ProjectComponent>()
                .ToTable("ProjectComponent");
            modelBuilder.Entity<ProjectComponent>()
                .HasKey(pc => pc.ProjectComponentID);
            modelBuilder.Entity<ProjectComponent>()
                .HasIndex(pc => new { pc.ProjectID, pc.ComponentID })
                .IsUnique();
            modelBuilder.Entity<User>()
                .HasIndex(u => u.EmployeeBadgeNumber)
                .IsUnique();
            modelBuilder.Entity<ComponentMPNLocation>()
                .HasIndex(cl => new { cl.MPNID, cl.RackID })
                .IsUnique();
            modelBuilder.Entity<ComponentMPN>()
                .HasIndex(cmpn => new { cmpn.ComponentID, cmpn.ManufacturerCode })
                .IsUnique();
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Project)
                .WithMany(p => p.Transactions)
                .HasForeignKey(t => t.ProjectID)
                .IsRequired(false);
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.ComponentMPN)
                .WithMany()
                .HasForeignKey(t => t.MPNID)
                .IsRequired(true);
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Rack)
                .WithMany()
                .HasForeignKey(t => t.RackID)
                .IsRequired(true);
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.User)
                .WithMany(u => u.Transactions)
                .HasForeignKey(t => t.UserID)
                .IsRequired(true);

            base.OnModelCreating(modelBuilder);
        }
    }
}
