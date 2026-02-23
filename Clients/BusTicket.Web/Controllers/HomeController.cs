using Microsoft.AspNetCore.Mvc;
namespace BusTicket.Web.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => RedirectToAction("Login", "Auth");
    }
}