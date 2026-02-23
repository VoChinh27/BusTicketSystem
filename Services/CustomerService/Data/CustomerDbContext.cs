using Microsoft.EntityFrameworkCore;
using BusTicket.Services.CustomerService.Models;

namespace BusTicket.Services.CustomerService.Data
{
    public class CustomerDbContext : DbContext
    {
        public CustomerDbContext(DbContextOptions<CustomerDbContext> options) : base(options) { }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Username = "admin", Password = "123", FullName = "Quản trị viên", Role = "Admin" },
                new User { Id = 2, Username = "khachhang", Password = "123", FullName = "Khách hàng VIP", Role = "User" }
            );
        }
    }
}