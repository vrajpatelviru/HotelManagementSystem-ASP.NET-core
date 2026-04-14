using HotelManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }
        //add user
        public DbSet<User> Users { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Hotel> Hotels { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<RoomUnit> RoomUnits { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Billing> Billings { get; set; }
        public DbSet<Refunds> Refunds { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // -------------------------
            // HOTEL RELATIONSHIPS
            // -------------------------
            modelBuilder.Entity<Hotel>()
                .HasOne(h => h.owner)
                .WithMany(a => a.hotels)
                .HasForeignKey(h => h.owner_id)
                .HasConstraintName("FK_Hotels_Admins_owner_id")
                .OnDelete(DeleteBehavior.Restrict);
            // Hotel -> Rooms (CASCADE)
            modelBuilder.Entity<Room>()
                .HasOne(r => r.hotel)
                .WithMany(h => h.rooms)
                .HasForeignKey(r => r.hotel_id)
                .OnDelete(DeleteBehavior.Cascade);

            // Hotel -> RoomUnits (RESTRICT)
            modelBuilder.Entity<RoomUnit>()
                .HasOne(ru => ru.hotel)
                .WithMany(h => h.room_units)
                .HasForeignKey(ru => ru.hotel_id)
                .OnDelete(DeleteBehavior.Restrict);


            // -------------------------
            // ROOM RELATIONSHIPS
            // -------------------------

            // Room -> RoomUnits (CASCADE)
            modelBuilder.Entity<RoomUnit>()
                .HasOne(ru => ru.room)
                .WithMany(r => r.room_units)
                .HasForeignKey(ru => ru.room_id)
                .OnDelete(DeleteBehavior.Cascade);

            // Room -> Bookings (RESTRICT)
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.room)
                .WithMany(r => r.bookings)
                .HasForeignKey(b => b.room_id)
                .OnDelete(DeleteBehavior.Restrict);


            // -------------------------
            // ROOMUNIT RELATIONSHIPS
            // -------------------------

            // RoomUnit -> Bookings (RESTRICT)
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.unit)
                .WithMany(ru => ru.bookings)
                .HasForeignKey(b => b.unit_id)
                .OnDelete(DeleteBehavior.Restrict);


            // -------------------------
            // HOTEL -> BOOKINGS (RESTRICT)
            // -------------------------

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.hotel)
                .WithMany()
                .HasForeignKey(b => b.hotel_id)
                .OnDelete(DeleteBehavior.Restrict);


            // -------------------------
            // USER RELATIONSHIPS
            // -------------------------

            // User -> Bookings (RESTRICT)
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.user)
                .WithMany(u => u.bookings)
                .HasForeignKey(b => b.user_id)
                .OnDelete(DeleteBehavior.Restrict);

            // User -> Billings (RESTRICT)
            modelBuilder.Entity<Billing>()
                .HasOne(b => b.user)
                .WithMany(u => u.billings)
                .HasForeignKey(b => b.user_id)
                .OnDelete(DeleteBehavior.Restrict);


            // -------------------------
            // BOOKING RELATIONSHIPS
            // -------------------------

            // Booking -> Billings (CASCADE)
            modelBuilder.Entity<Billing>()
                .HasOne(b => b.booking)
                .WithMany(bk => bk.billings)
                .HasForeignKey(b => b.booking_id)
                .OnDelete(DeleteBehavior.Cascade);

            // Booking -> Refunds (CASCADE)
            modelBuilder.Entity<Refunds>()
                .HasOne(r => r.booking)
                .WithMany(bk => bk.refunds)
                .HasForeignKey(r => r.booking_id)
                .OnDelete(DeleteBehavior.Cascade);
        }


    }

}
