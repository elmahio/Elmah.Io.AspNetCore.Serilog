using Elmah.Io.AspNetCore.Serilog.AspNetCore.Net10.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Elmah.Io.AspNetCore.Serilog.AspNetCore.Net10.Controllers
{
    public class HomeController(ILogger<HomeController> logger) : Controller
    {
        public IActionResult Index()
        {
            logger.LogWarning("Someone requested the frontpage");
            return View();
        }

        public IActionResult Privacy()
        {
            try
            {
                var i = 0;
                var _ = 42 / i;
            }
            catch (Exception e)
            {
                logger.LogError(e, "Error during Privacy");
            }

            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
