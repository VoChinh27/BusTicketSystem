using System;

namespace BusTicket.Shared.DTOs
{
    public class ScheduleDto
    {
        public int Id { get; set; }
        public string RouteName { get; set; }
        public DateTime DepartureTime { get; set; }
        public decimal Price { get; set; }
        public int AvailableSeats { get; set; }
    }
}