namespace BusTicket.Services.TicketService.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int ScheduleId { get; set; }
        public int SeatNumber { get; set; } // THÊM CỘT NÀY
        public string Status { get; set; } = "PENDING";
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}