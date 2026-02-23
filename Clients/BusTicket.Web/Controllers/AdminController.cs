using Microsoft.AspNetCore.Mvc;
using BusTicket.Web.Services;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.Linq;
using System.Collections.Generic;

namespace BusTicket.Web.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApiGatewayService _api;
        public AdminController(ApiGatewayService api) { _api = api; }

        // Màn hình Tổng quan (Dashboard)
        // Màn hình Tổng quan (Dashboard)
        public async Task<IActionResult> Dashboard()
        {
            if (HttpContext.Session.GetString("Role") != "Admin") return RedirectToAction("Index", "Booking");

            var tickets = await _api.GetAllTickets();
            var schedules = await _api.GetSchedules();
            var users = await _api.GetAllUsers();

            // Tính toán thống kê
            int totalTickets = tickets.Count;
            int totalUsers = users.Count(u => u.role == "User" || u.Role == "User");

            // Tính tổng doanh thu (Chỉ tính vé CONFIRMED)
            decimal totalRevenue = 0;
            var detailedTickets = new List<dynamic>();

            foreach (var t in tickets)
            {
                // Dùng Convert.ToInt32 kết hợp '??' để lấy ID cực kỳ an toàn, không sợ null
                int sId = Convert.ToInt32(t.scheduleId ?? t.ScheduleId ?? 0);
                int cId = Convert.ToInt32(t.customerId ?? t.CustomerId ?? 0);

                var schedule = schedules.FirstOrDefault(s => s.Id == sId);
                var user = users.FirstOrDefault(u => Convert.ToInt32(u.id ?? u.Id ?? 0) == cId);

                decimal price = schedule?.Price ?? 0;
                string status = t.status ?? t.Status;

                if (status == "CONFIRMED") totalRevenue += price;

                // Gom dữ liệu để hiện lên bảng
                detailedTickets.Add(new
                {
                    TicketId = t.id ?? t.Id,
                    CustomerName = user?.fullName ?? user?.FullName ?? "Khách vãng lai",
                    RouteName = schedule?.RouteName ?? "N/A",
                    SeatNumber = Convert.ToInt32(t.seatNumber ?? t.SeatNumber ?? 0),
                    Price = price,
                    Status = status,
                    BookingDate = t.createdDate ?? t.CreatedDate
                });
            }

            ViewBag.TotalTickets = totalTickets;
            ViewBag.TotalUsers = totalUsers;
            ViewBag.TotalRevenue = totalRevenue;

            return View(detailedTickets);
        }

        // Màn hình quản lý Khách hàng
        public async Task<IActionResult> Users()
        {
            if (HttpContext.Session.GetString("Role") != "Admin") return RedirectToAction("Index", "Booking");
            var users = await _api.GetAllUsers();
            return View(users);
        }
    }
}