using System.Collections.Generic;
using BusTicket.Shared.DTOs;

namespace BusTicket.Web.Models
{
    public class BookingViewModel
    {
        public List<ScheduleDto> Schedules { get; set; } = new List<ScheduleDto>();
    }
}