using DBFIRSTDEMO.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace DBFIRSTDEMO.Controllers
{
    [Authorize]
    public class LocationController : Controller
    {
        private readonly TestDbContext _context;

        public LocationController(TestDbContext context)
        {
            _context = context;
        }

       
        public IActionResult Index()
        {
            var joinedData = (from city in _context.Cities
                             join state in _context.States on city.StateId equals state.Id
                             join country in _context.Countries on state.CountryId equals country.Id
                             select new LocationReportViewModel
                             {
                                 CityName = city.Name,
                                 StateName = state.Name,
                                 CountryName = country.Name
                             }).ToList();

            return View(joinedData);
        }

     
        public IActionResult CascadingDemo()
        {
            ViewBag.Countries = new SelectList(_context.Countries, "Id", "Name");
            return View();
        }

        [HttpGet]
        public JsonResult GetStates(int countryId)
        {
            var states = _context.States
                                .Where(s => s.CountryId == countryId)
                                .Select(s => new { id = s.Id, name = s.Name })
                                .ToList();
            return Json(states);
        }

        [HttpGet]
        public JsonResult GetCities(int stateId)
        {
            var cities = _context.Cities
                                .Where(c => c.StateId == stateId)
                                .Select(c => new { id = c.Id, name = c.Name })
                                .ToList();
            return Json(cities);
        }
    }

    public class LocationReportViewModel
    {
        public string? CityName { get; set; }
        public string? StateName { get; set; }
        public string? CountryName { get; set; }
    }
}
