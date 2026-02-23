using BusTicket.Services.TicketService.Data;
using BusTicket.Services.TicketService.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// DB
builder.Services.AddDbContext<TicketDbContext>(options =>
    options.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=Bus_TicketDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;"));

// Repository
builder.Services.AddScoped<ITicketRepository, TicketRepository>();

// HttpClients (Cấu hình port cứng để gọi nhau)
builder.Services.AddHttpClient("ScheduleClient", c => c.BaseAddress = new Uri("http://localhost:5002"));
builder.Services.AddHttpClient("PaymentClient", c => c.BaseAddress = new Uri("http://localhost:5003"));

builder.Services.AddControllers();
var app = builder.Build();
app.MapControllers();
app.Run();