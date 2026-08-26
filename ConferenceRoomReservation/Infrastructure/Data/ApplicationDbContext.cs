using ConferenceRoomReservation.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace ConferenceRoomReservation.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<ConferenceRoom> ConferenceRooms { get; set; }

        public DbSet<AddedService> AddedServices { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderService> OrderServices { get; set; }

        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ConferenceRoom>()
                .HasMany(cr => cr.AddedServices)
                .WithMany(a => a.ConferenceRooms)
                .UsingEntity(j => j.ToTable("ConferenceRoomAddedServices")); // Many-to-many relationship between ConferenceRoom and AddedService

            modelBuilder.Entity<Order>()
                .HasMany(o => o.OrderServices)
                .WithOne(os => os.Order)
                .HasForeignKey(os => os.OrderId); // One-to-many relationship between Order and OrderService

            modelBuilder.Entity<AddedService>()
                 .HasMany(a => a.OrderServices)
                 .WithOne(os => os.AddedService)
                 .HasForeignKey(os => os.AddedServiceId);

            modelBuilder.Entity<User>()
                .HasMany(u => u.Orders)
                .WithOne(o => o.Customer)
                .HasForeignKey(o => o.CustomerId); // One-to-many relationship between User and Order
        }

    }

}
