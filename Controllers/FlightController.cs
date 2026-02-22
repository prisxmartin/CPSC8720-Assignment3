using Microsoft.AspNetCore.Mvc;
using Flight.Models;
using System.Linq;

namespace Flight.Controllers
{
    public class FlightController : Controller
    {
        private readonly FlightContext context;

        public FlightController(FlightContext ctx)
        {
            context = ctx;
        }

        // INDEX
        public IActionResult Index()
        {
            var flights = context.Flights
                .OrderBy(f => f.Date)
                .ToList();

            return View(flights);
        }

        // ADD (GET)
        [HttpGet]
        public IActionResult Add()
        {
            return View("Edit", new FlightModel());
        }

        // EDIT (GET)
        [HttpGet]
        public IActionResult Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var flight = context.Flights
                .FirstOrDefault(f => f.FlightNumber.ToLower() == id.ToLower());

            if (flight == null)
                return NotFound();

            return View(flight);
        }

        // ADD / EDIT (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(FlightModel flight)
        {
            if (!ModelState.IsValid)
                return View(flight);

            var existing = context.Flights
                .FirstOrDefault(f => f.FlightNumber.ToLower() == flight.FlightNumber.ToLower());

            if (existing == null)
            {
                context.Flights.Add(flight);
            }
            else
            {
                existing.From = flight.From;
                existing.To = flight.To;
                existing.Date = flight.Date;
                existing.Price = flight.Price;
            }

            context.SaveChanges();
            return RedirectToAction("Index");
        }

        // DETAILS
        [HttpGet]
        public IActionResult Details(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var flight = context.Flights
                .FirstOrDefault(f => f.FlightNumber.ToLower() == id.ToLower());

            if (flight == null)
                return NotFound();

            return View(flight);
        }

        // DELETE (GET)
        [HttpGet]
        public IActionResult Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var flight = context.Flights
                .FirstOrDefault(f => f.FlightNumber.ToLower() == id.ToLower());

            if (flight == null)
                return NotFound();

            return View(flight);
        }

        // DELETE (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(string id)
        {
            var flight = context.Flights
                .FirstOrDefault(f => f.FlightNumber.ToLower() == id.ToLower());

            if (flight != null)
            {
                context.Flights.Remove(flight);
                context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}