using BusTicket.Services.ScheduleService.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ScheduleDbContext>(options =>
    options.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=Bus_ScheduleDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;"
    , sqlOptions => sqlOptions.EnableRetryOnFailure()));

builder.Services.AddControllers();
var app = builder.Build();
app.MapControllers();
app.Run();