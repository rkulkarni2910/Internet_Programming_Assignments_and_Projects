using Microsoft.AspNetCore.Mvc;
using MetricSystem.Models;

namespace MetricSystem.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View(new TemperatureConverterModel());
        }

        [HttpPost]
        public IActionResult Index(TemperatureConverterModel model)
        {
            // Check for model binding errors for FahrenheitValue
            if (!ModelState.IsValid)
            {
                if (ModelState["FahrenheitValue"] != null && ModelState["FahrenheitValue"].Errors.Count > 0)
                {
                    ModelState.AddModelError("", "Please enter a valid number for Fahrenheit value.");
                }
                return View(model);
            }
            model.Convert();
            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}