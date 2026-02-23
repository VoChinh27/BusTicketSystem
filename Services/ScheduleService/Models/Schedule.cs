using System;

namespace BusTicket.Services.ScheduleService.Models
{
    public class Schedule
    {
        public int Id { get; set; }
        public string RouteName { get; set; }
        public DateTime DepartureTime { get; set; }
        public decimal Price { get; set; }
        public int AvailableSeats { get; set; }
    }
}