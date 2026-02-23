using Microsoft.AspNetCore.Mvc;
using BusTicket.Web.Services;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace BusTicket.Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly ApiGatewayService _api;
        public AuthController(ApiGatewayService api) { _api = api; }

        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            var result = await _api.Login(username, password);

            if (!string.IsNullOrEmpty(result.Token))
            {
                HttpContext.Session.SetString("Token", result.Token);
                HttpContext.Session.SetString("Role", result.Role ?? "User");

                // CHÍNH LÀ CHỖ NÀY: Xóa dòng số 1 cũ, lấy đúng ID của người đăng nhập
                HttpContext.Session.SetInt32("UserId", result.UserId);

                return RedirectToAction("Index", "Booking");
            }

            ViewBag.Error = "Đăng nhập thất bại. Kiểm tra lại tài khoản/mật khẩu.";
            return View();
        }

        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(string username, string password, string fullName)
        {
            var success = await _api.Register(username, password, fullName);
            if (success)
            {
                ViewBag.Message = "Đăng ký thành công! Vui lòng đăng nhập.";
                return View("Login");
            }

            ViewBag.Error = "Đăng ký thất bại (Tài khoản có thể đã tồn tại).";
            return View();
        }

        // Thêm hàm Đăng xuất để xóa sạch Session
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}