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


            // Configure properties for ConferenceRoom entity

            modelBuilder.Entity<ConferenceRoom>()
                .Property(cr => cr.Name)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<ConferenceRoom>()
               .HasIndex(a => a.Name)
               .IsUnique();

            modelBuilder.Entity<ConferenceRoom>()
                .Property(cr => cr.PricePerHour)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ConferenceRoom>()
                .Property(cr => cr.CreatedAt)
                .IsRequired();

            // Configure properties for AddedService entity

            modelBuilder.Entity<AddedService>()
                .Property(a => a.Name)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<AddedService>()
                .Property(a => a.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<AddedService>()
                .HasIndex(a => a.Name)
                .IsUnique();

            modelBuilder.Entity<AddedService>()
                .Property(a => a.CreatedAt)
                .IsRequired();

            // Configure properties for OrderService entity


            modelBuilder.Entity<OrderService>()
                .Property(os => os.PriceAtBooking)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderService>()
                .Property(os => os.NameAtBooking)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<OrderService>()
                .HasKey(os => new {
                    os.OrderId, os.AddedServiceId 
                });

            modelBuilder.Entity<Order>()
                .HasMany(o => o.OrderServices)
                .WithOne(os => os.Order)
                .HasForeignKey(os => os.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure properties for User entity

            modelBuilder.Entity<User>()
                .Property(u => u.Name)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<User>()
                .Property(u => u.PhoneNumber)
                .IsRequired()
                .HasMaxLength(15);

            modelBuilder.Entity<User>()
                .Property(u => u.CreatedAt)
                .IsRequired();

            // Configure properties for OrderReceipt entity

            modelBuilder.Entity<OrderReceipt>()
                .HasKey(r => r.OrderId);

            

            modelBuilder.Entity<OrderReceipt>()
                .Property(r => r.UserName)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<OrderReceipt>()
                .Property(r => r.UserPhoneNumber)
                .IsRequired()
                .HasMaxLength(15);

            modelBuilder.Entity<OrderReceipt>()
                .Property(r => r.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderReceipt>()
                .Property(r => r.CreatedAt)
                .IsRequired();

            // Configure properties for Order entity

            modelBuilder.Entity<Order>()
                .Property(o => o.StartTime)
                .IsRequired();

            modelBuilder.Entity<Order>()
                .Property(o => o.EndTime)
                .IsRequired();

            modelBuilder.Entity<Order>()
                .Property(o => o.CreatedAt)
                .IsRequired();

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Receipt)
                .WithOne(r => r.Order)
                .HasForeignKey<OrderReceipt>(r => r.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

        }



    }

}
