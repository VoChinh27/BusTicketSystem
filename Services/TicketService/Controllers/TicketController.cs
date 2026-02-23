using BusTicket.Services.TicketService.Models;
using BusTicket.Services.TicketService.Repositories;
using BusTicket.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace BusTicket.Services.TicketService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketController : ControllerBase
    {
        private readonly ITicketRepository _repo;
        private readonly IHttpClientFactory _clientFactory;
        private readonly Data.TicketDbContext _context;

        // 2. SỬA LẠI CONSTRUCTOR ĐỂ NHẬN THÊM CONTEXT:
        public TicketController(ITicketRepository repo, IHttpClientFactory clientFactory, Data.TicketDbContext context)
        {
            _repo = repo;
            _clientFactory = clientFactory;
            _context = context; // Gán giá trị
        }

        [HttpPost]
        public async Task<IActionResult> BookTicket([FromBody] BookingRequestDto request)
        {
            Models.Ticket ticket = null;

            // =======================================================
            // BƯỚC 1: DÙNG TRANSACTION KHÓA CHẶT DB ĐỂ KIỂM TRA & XÍ CHỖ
            // =======================================================
            using (var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable))
            {
                try
                {
                    // Kiểm tra xem ghế đã có người xí chưa
                    bool isSeatTaken = _context.Tickets.Any(t =>
                        t.ScheduleId == request.ScheduleId &&
                        t.SeatNumber == request.SeatNumber &&
                        (t.Status == "CONFIRMED" || t.Status == "PENDING"));

                    if (isSeatTaken)
                    {
                        return BadRequest($"Ghế số {request.SeatNumber} đã có người nhanh tay hơn đặt mất rồi!");
                    }

                    // Nếu trống, lập tức tạo vé và LƯU
                    ticket = new Models.Ticket
                    {
                        CustomerId = request.CustomerId,
                        ScheduleId = request.ScheduleId,
                        SeatNumber = request.SeatNumber,
                        Status = "PENDING",
                        CreatedDate = DateTime.Now
                    };

                    _context.Tickets.Add(ticket);
                    await _context.SaveChangesAsync();

                    // Lệnh này xách nhận mở khóa DB. Ai đến sau sẽ đọc được dữ liệu mới nhất.
                    await transaction.CommitAsync();
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    return BadRequest("Hệ thống đang bận xử lý, vui lòng thử lại!");
                }
            }


            // =======================================================
            // BƯỚC 2: GIAO TIẾP VỚI SCHEDULE SERVICE
            // =======================================================
            var scheduleClient = _clientFactory.CreateClient("ScheduleClient");
            var scheduleRes = await scheduleClient.GetAsync($"/api/schedule/{request.ScheduleId}");

            if (!scheduleRes.IsSuccessStatusCode)
            {
                ticket.Status = "CANCELLED";
                _context.Tickets.Update(ticket);
                await _context.SaveChangesAsync();
                return BadRequest("Không tìm thấy chuyến xe");
            }

            var scheduleData = await scheduleRes.Content.ReadFromJsonAsync<ScheduleDto>();
            if (scheduleData.AvailableSeats <= 0)
            {
                ticket.Status = "CANCELLED";
                _context.Tickets.Update(ticket);
                await _context.SaveChangesAsync();
                return BadRequest("Xe đã hết chỗ!");
            }

            // =======================================================
            // BƯỚC 3: GỌI THANH TOÁN (PAYMENT SERVICE)
            // =======================================================
            var paymentClient = _clientFactory.CreateClient("PaymentClient");
            var payRes = await paymentClient.PostAsJsonAsync("/api/payment/process", new { Amount = scheduleData.Price });

            if (payRes.IsSuccessStatusCode)
            {
                ticket.Status = "CONFIRMED";
                _context.Tickets.Update(ticket);
                await _context.SaveChangesAsync();

                await scheduleClient.PostAsync($"/api/schedule/decrease-seat/{request.ScheduleId}", null);
                return Ok("Đặt vé thành công");
            }
            else
            {
                ticket.Status = "CANCELLED";
                _context.Tickets.Update(ticket);
                await _context.SaveChangesAsync();
                return BadRequest("Thanh toán thất bại");
            }
        }
        // Lấy danh sách các ghế đã được đặt (Màu đỏ)
        [HttpGet("schedule/{scheduleId}/booked-seats")]
        public IActionResult GetBookedSeats(int scheduleId)
        {
            var bookedSeats = _context.Tickets
                .Where(t => t.ScheduleId == scheduleId && t.Status != "CANCELLED")
                .Select(t => t.SeatNumber)
                .ToList();
            return Ok(bookedSeats);
        }

        // Lấy lịch sử mua vé của 1 khách hàng
        [HttpGet("history/{customerId}")]
        public IActionResult GetHistory(int customerId)
        {
            var tickets = _context.Tickets
                .Where(t => t.CustomerId == customerId)
                .OrderByDescending(t => t.CreatedDate)
                .ToList();
            return Ok(tickets);
        }
        // Lấy danh sách toàn bộ vé trên hệ thống
        [HttpGet("all")]
        public IActionResult GetAllTickets()
        {
            var tickets = _context.Tickets.OrderByDescending(t => t.CreatedDate).ToList();
            return Ok(tickets);
        }

        [HttpPost("cancel/{ticketId}")]
        public async Task<IActionResult> CancelTicket(int ticketId)
        {
            var ticket = _context.Tickets.Find(ticketId);
            if (ticket == null || ticket.Status == "CANCELLED") return BadRequest("Vé không hợp lệ hoặc đã bị hủy.");

            // 1. Gọi PaymentService để hoàn tiền (Mô phỏng)
            var paymentClient = _clientFactory.CreateClient("PaymentClient");
            var payRes = await paymentClient.PostAsJsonAsync("/api/payment/refund", new { TicketId = ticketId });

            if (!payRes.IsSuccessStatusCode) return BadRequest("Lỗi hệ thống hoàn tiền.");

            // 2. Gọi ScheduleService để cộng lại 1 ghế
            var scheduleClient = _clientFactory.CreateClient("ScheduleClient");
            await scheduleClient.PostAsync($"/api/schedule/increase-seat/{ticket.ScheduleId}", null);

            // 3. Đổi trạng thái vé thành CANCELLED
            ticket.Status = "CANCELLED";
            _context.SaveChanges();

            return Ok("Hủy vé và hoàn tiền thành công!");
        }
    }

}