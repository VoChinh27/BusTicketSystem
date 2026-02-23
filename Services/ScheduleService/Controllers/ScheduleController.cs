using Microsoft.AspNetCore.Mvc;
using BusTicket.Services.ScheduleService.Data;
using BusTicket.Shared.DTOs;
using System.Linq;

namespace BusTicket.Services.ScheduleService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ScheduleController : ControllerBase
    {
        private readonly ScheduleDbContext _context;

        public ScheduleController(ScheduleDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var data = _context.Schedules.Select(s => new ScheduleDto
            {
                Id = s.Id,
                RouteName = s.RouteName,
                DepartureTime = s.DepartureTime,
                Price = s.Price,
                AvailableSeats = s.AvailableSeats
            }).ToList();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var s = _context.Schedules.Find(id);
            if (s == null) return NotFound();
            return Ok(new ScheduleDto { Id = s.Id, RouteName = s.RouteName, Price = s.Price, AvailableSeats = s.AvailableSeats });
        }

        [HttpPost("decrease-seat/{id}")]
        public IActionResult DecreaseSeat(int id)
        {
            var s = _context.Schedules.Find(id);
            if (s == null || s.AvailableSeats <= 0) return BadRequest("Hết vé");
            s.AvailableSeats--;
            _context.SaveChanges();
            return Ok();
        }

        // THÊM CHUYẾN XE MỚI
        [HttpPost]
        public IActionResult Create([FromBody] ScheduleDto dto)
        {
            var schedule = new Models.Schedule
            {
                RouteName = dto.RouteName,
                DepartureTime = dto.DepartureTime,
                Price = dto.Price,
                AvailableSeats = dto.AvailableSeats
            };
            _context.Schedules.Add(schedule);
            _context.SaveChanges();
            return Ok();
        }

        // SỬA CHUYẾN XE
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] ScheduleDto dto)
        {
            var s = _context.Schedules.Find(id);
            if (s == null) return NotFound();

            s.RouteName = dto.RouteName;
            s.DepartureTime = dto.DepartureTime;
            s.Price = dto.Price;
            s.AvailableSeats = dto.AvailableSeats;

            _context.SaveChanges();
            return Ok();
        }

        // XÓA CHUYẾN XE
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var s = _context.Schedules.Find(id);
            if (s == null) return NotFound();

            _context.Schedules.Remove(s);
            _context.SaveChanges();
            return Ok();
        }


        // Cộng lại 1 ghế khi có khách hủy vé
        [HttpPost("increase-seat/{id}")]
        public IActionResult IncreaseSeat(int id)
        {
            var schedule = _context.Schedules.Find(id);
            if (schedule == null) return NotFound();

            schedule.AvailableSeats += 1; // Cộng lại ghế
            _context.SaveChanges();
            return Ok();
        }
    }
}