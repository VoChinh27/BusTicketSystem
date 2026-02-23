namespace BusTicket.Shared.DTOs
{
    public class BookingRequestDto
    {
        public int CustomerId { get; set; }
        public int ScheduleId { get; set; }
        public int SeatNumber { get; set; }
    }
}