using CAPA.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CAPA.Data
{
    // AppDbContext.cs (EF Core Context)
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public DbSet<NonConformity> NonConformities { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<CAPA.Models.Action> Actions { get; set; }
        // ... other DbSets
  

        public DbSet<WorkflowStep> WorkflowSteps { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure key constraints and relationships
            builder.Entity<NonConformity>()
                .HasIndex(n => n.NCRNumber)
                .IsUnique();

            // Configure Audit Fields on save
            // ... (Audit logic implemented in SaveChanges)
        }

        // Overriding SaveChanges to automatically set CreatedAt/UpdatedAt
        public override int SaveChanges()
        {
            // Logic to set CreatedAt/UpdatedAt timestamps
            return base.SaveChanges();
        }
    }
}
