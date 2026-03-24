using Microsoft.AspNetCore.Mvc;
using TutoringApp.Models;

namespace TutoringApp.Controllers
{
    public class TutoringController : Controller
    {
        [HttpGet]
        public IActionResult Index() => View();

        [HttpPost]
        public IActionResult Calculate(TutoringFee model)
        {
            double totalFee = model.HourlyRate * model.TotalHours;

            ViewData["TotalFee"] = totalFee.ToString("N2");
            return View("Index",model);

        }
    }
}