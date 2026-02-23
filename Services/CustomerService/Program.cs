using BusTicket.Services.CustomerService.Data;
using BusTicket.Services.CustomerService.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// DB Config
// Sửa dòng này
// Sửa đoạn .UseSqlServer thành:
builder.Services.AddDbContext<CustomerDbContext>(options =>
    options.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=Bus_CustomerDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;"));

builder.Services.AddScoped<JwtService>();
builder.Services.AddControllers();

var app = builder.Build();
app.MapControllers();
app.Run();