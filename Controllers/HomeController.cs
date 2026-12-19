using Microsoft.AspNetCore.Mvc;
using PatilDealership.Models;

namespace PatilDealership.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();

        public IActionResult About() => View();

        public IActionResult Services() => View();

        public IActionResult Photo()
        {
            var cars = CarData.GetAllCars();
            return View(cars);
        }

        public IActionResult Video() => View();

        public IActionResult Contact() => View();

        [HttpPost]
        public IActionResult Contact(Inquiry inquiry)
        {
            if (string.IsNullOrWhiteSpace(inquiry.FullName))
            {
                TempData["Error"] = "Please enter your full name.";
                return RedirectToAction("Contact");
            }

            inquiry.Type = "Contact";
            // Next step: Save inquiry to SQL Server using Entity Framework Core
            TempData["Success"] = $"Thank you, {inquiry.FullName}! Your inquiry has been received.";
            return RedirectToAction("Contact");
        }

        public IActionResult Brand(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return RedirectToAction("Index");

            var cars = CarData.GetAllCars()
                .Where(c => c.Brand.Equals(id, StringComparison.OrdinalIgnoreCase))
                .ToList();

            ViewData["BrandName"] = id;
            return View(cars);
        }

        [HttpPost]
        public IActionResult BookMeeting(Inquiry inquiry, string returnBrand)
        {
            if (string.IsNullOrWhiteSpace(inquiry.FullName))
            {
                TempData["Error"] = "Please enter your name to book a meeting.";
                return RedirectToAction("Brand", new { id = returnBrand });
            }

            inquiry.Type = "Meeting";
            // Next step: Save booking to SQL Server using Entity Framework Core
            TempData["Success"] = $"Thank you {inquiry.FullName}, your meeting is booked!";
            return RedirectToAction("Brand", new { id = returnBrand });
        }
    }
}