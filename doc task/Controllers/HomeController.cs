using System.Diagnostics;
using doc_task.DataAccess;
using doc_task.Models;
using Microsoft.AspNetCore.Mvc;

namespace doc_task.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private ApplicationDBContext _dbContext=new();
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            var doctors = _dbContext.Doctors;
            return View(doctors.ToList());
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult BookAppointment()
        {
            var doctors = _dbContext.Doctors;
            return View(doctors.ToList());
        }
        public IActionResult CompleteAppointment()
        {
            return View();
        }
        public IActionResult ReservationsManagement()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
