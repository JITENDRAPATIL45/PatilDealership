using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatilDealership.Data;
using PatilDealership.Models;

namespace PatilDealership.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;

        public HomeController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index() => View();

        public async Task<IActionResult> Brand(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return RedirectToAction("Index");

            var cars = await _db.Cars
                .Where(c => c.Brand.ToLower() == id.ToLower())
                .ToListAsync();

            ViewData["BrandName"] = id;
            return View(cars);
        }

        public IActionResult About() => View();

        public IActionResult Services() => View();

        public async Task<IActionResult> Photo()
        {
            var cars = await _db.Cars.ToListAsync();
            return View(cars);
        }

        public IActionResult Video() => View();

        public IActionResult Contact() => View();

        [HttpPost]
        public async Task<IActionResult> Contact(ContactMessage contact)
        {
            if (string.IsNullOrWhiteSpace(contact.FullName))
            {
                TempData["Error"] = "Please enter your full name.";
                return RedirectToAction("Contact");
            }

            contact.CreatedAt = DateTime.Now;
            _db.ContactMessages.Add(contact);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Thank you, {contact.FullName}! Your inquiry has been saved.";
            return RedirectToAction("Contact");
        }

        [HttpPost]
        public async Task<IActionResult> BookMeeting(MeetingBooking booking, string returnBrand)
        {
            if (string.IsNullOrWhiteSpace(booking.FullName))
            {
                TempData["Error"] = "Please enter your name to book a meeting.";
                return RedirectToAction("Brand", new { id = returnBrand });
            }

            booking.CreatedAt = DateTime.Now;
            _db.MeetingBookings.Add(booking);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Thank you {booking.FullName}, your meeting is booked and saved!";
            return RedirectToAction("Brand", new { id = returnBrand });
        }

        public async Task<IActionResult> Inquiries()
        {
            ViewBag.Contacts = await _db.ContactMessages
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            ViewBag.Meetings = await _db.MeetingBookings
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();

            return View();
        }
    }
}