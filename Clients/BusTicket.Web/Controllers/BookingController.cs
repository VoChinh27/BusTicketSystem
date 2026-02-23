using BusTicket.Shared.DTOs;
using BusTicket.Web.Models;
using BusTicket.Web.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace BusTicket.Web.Controllers
{
    public class BookingController : Controller
    {
        private readonly ApiGatewayService _api;
        public BookingController(ApiGatewayService api) { _api = api; }

        public async Task<IActionResult> Index()
        {
            // Lấy Role từ Session đẩy ra ViewBag cho giao diện đọc
            ViewBag.Role = HttpContext.Session.GetString("Role");

            var schedules = await _api.GetSchedules();
            return View(new BookingViewModel { Schedules = schedules });
        }

        // ==========================================
        // --- CÁC HÀM DÀNH CHO KHÁCH HÀNG ---
        // ==========================================

        // 1. Mở giao diện chọn ghế (Sơ đồ xe)
        public async Task<IActionResult> Checkout(int scheduleId)
        {
            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (userId == 0) return RedirectToAction("Login", "Auth");

            // Truyền dữ liệu chuyến xe và các ghế ĐÃ CÓ NGƯỜI ĐẶT sang View
            ViewBag.Schedule = await _api.GetScheduleById(scheduleId);
            ViewBag.BookedSeats = await _api.GetBookedSeats(scheduleId);

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ProcessCheckout(int scheduleId, string selectedSeats)
        {
            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (userId == 0) return RedirectToAction("Login", "Auth");

            if (string.IsNullOrEmpty(selectedSeats)) return RedirectToAction("Index");

            // Tách chuỗi ghế (VD: "1,2,5") thành mảng các số
            var seats = selectedSeats.Split(',');
            bool allSuccess = true;

            // Chạy vòng lặp để mua từng ghế
            foreach (var seatStr in seats)
            {
                if (int.TryParse(seatStr, out int seatNo))
                {
                    var success = await _api.BookTicket(scheduleId, userId, seatNo);
                    if (!success) allSuccess = false; // Đánh dấu nếu có ghế lỗi
                }
            }

            TempData["Message"] = allSuccess ? "Đặt vé thành công tất cả các ghế!" : "Một số ghế đặt thất bại do đã có người nhanh tay hơn.";
            return RedirectToAction("History");
        }

        // 3. Trang hiển thị Lịch sử đặt vé
        public async Task<IActionResult> History()
        {
            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (userId == 0) return RedirectToAction("Login", "Auth");

            var history = await _api.GetHistory(userId);
            return View(history);
        }

        // Xử lý yêu cầu hủy vé
        public async Task<IActionResult> CancelTicket(int ticketId)
        {
            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (userId == 0) return RedirectToAction("Login", "Auth");

            var success = await _api.CancelTicket(ticketId);
            TempData["Message"] = success ? "Hủy vé và hoàn tiền thành công! Vị trí ghế đã được trả lại." : "Hủy vé thất bại. Vui lòng thử lại sau.";

            return RedirectToAction("History");
        }


        // ==========================================
        // --- CÁC HÀM DÀNH CHO ADMIN ---
        // ==========================================

        // 1. Mở giao diện Thêm mới
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("Role") != "Admin") return RedirectToAction("Index");
            return View();
        }

        // 2. Nhận dữ liệu từ form Thêm mới và lưu
        [HttpPost]
        public async Task<IActionResult> Create(ScheduleDto dto)
        {
            if (HttpContext.Session.GetString("Role") != "Admin") return RedirectToAction("Index");
            await _api.CreateSchedule(dto);
            return RedirectToAction("Index");
        }

        // 3. Mở giao diện Sửa (Lấy dữ liệu cũ đổ lên form)
        public async Task<IActionResult> Edit(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin") return RedirectToAction("Index");
            var schedule = await _api.GetScheduleById(id);
            if (schedule == null) return RedirectToAction("Index");
            return View(schedule);
        }

        // 4. Nhận dữ liệu Sửa và lưu
        [HttpPost]
        public async Task<IActionResult> Edit(ScheduleDto dto)
        {
            if (HttpContext.Session.GetString("Role") != "Admin") return RedirectToAction("Index");
            await _api.UpdateSchedule(dto.Id, dto);
            return RedirectToAction("Index");
        }

        // 5. Xóa (Bấm nút Xóa ngoài bảng là chạy luôn hàm này)
        public async Task<IActionResult> Delete(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin") return RedirectToAction("Index");
            await _api.DeleteSchedule(id);
            return RedirectToAction("Index");
        }
    }
}