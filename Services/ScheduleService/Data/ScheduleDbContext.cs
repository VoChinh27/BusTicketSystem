using Microsoft.EntityFrameworkCore;
using BusTicket.Services.ScheduleService.Models;
using System;

namespace BusTicket.Services.ScheduleService.Data
{
    public class ScheduleDbContext : DbContext
    {
        public ScheduleDbContext(DbContextOptions<ScheduleDbContext> options) : base(options) { }
        public DbSet<Schedule> Schedules { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 1. Fix lỗi cảnh báo Decimal (tiền tệ)
            modelBuilder.Entity<Schedule>()
                .Property(s => s.Price)
                .HasColumnType("decimal(18,2)");

            // 2. Fix lỗi DateTime.Now -> Dùng ngày cố định
            modelBuilder.Entity<Schedule>().HasData(
                new Schedule
                {
                    Id = 1,
                    RouteName = "Sài Gòn - Đà Lạt",
                    DepartureTime = new DateTime(2026, 5, 20, 22, 0, 0), // Năm, Tháng, Ngày, Giờ...
                    Price = 300000,
                    AvailableSeats = 40
                },
                new Schedule
                {
                    Id = 2,
                    RouteName = "Hà Nội - Sapa",
                    DepartureTime = new DateTime(2026, 5, 21, 8, 0, 0),
                    Price = 250000,
                    AvailableSeats = 2
                }
            );
        }
    }
}