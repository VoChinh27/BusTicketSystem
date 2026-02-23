using System;
namespace BusTicket.Shared.DTOs
{
    public class TicketDto
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int ScheduleId { get; set; }
        public int SeatNumber { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}