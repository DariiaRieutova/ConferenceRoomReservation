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

            // здесь будем настраивать связи
        }

    }

}
