using Microsoft.AspNetCore.Mvc;

namespace BusTicket.Services.PaymentService.Controllers
{
    // Class DTO nội bộ (vì không được thêm file vào Shared)
    public class PaymentRequest
    {
        public decimal Amount { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        [HttpPost("process")]
        public IActionResult Process([FromBody] PaymentRequest req)
        {
            // Logic giả lập: 80% thành công
            bool success = new Random().Next(1, 100) > 20;
            if (success) return Ok(new { Message = "Thanh toán thành công" });
            return BadRequest("Lỗi thanh toán");
        }

        [HttpPost("refund")]
        public IActionResult Refund([FromBody] dynamic request)
        {
            // Trong thực tế sẽ gọi API ngân hàng (VNPay, Momo...) để hoàn tiền
            // Ở đồ án mô phỏng, ta luôn trả về OK
            return Ok(new { Message = "Hoàn tiền thành công" });
        }
    }
}