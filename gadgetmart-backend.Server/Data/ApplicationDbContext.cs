

using gadgetmart_backend.Server.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace gadgetmart_backend.Server.Data
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
            public DbSet<Gadget> Gadgets { get; set; }
            public DbSet<Category> Categories { get; set; }
            public DbSet<GadgetImage> GadgetImages { get; set; }
            public DbSet<Order> Orders { get; set; }
            public DbSet<OrderItem> OrderItems { get; set; }





        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure table names and relationships explicitly (optional)
            modelBuilder.Entity<Gadget>()
                .ToTable("GADGET")
                .HasOne(g => g.Category)
                .WithMany(c => c.Gadgets)
                .HasForeignKey(g => g.CategoryId)
                .HasConstraintName("FK_GADGET_CATEGORY");
              

            modelBuilder.Entity<Category>()
                .ToTable("CATEGORY");
        }
    }

}
