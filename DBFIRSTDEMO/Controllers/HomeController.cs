using DBFIRSTDEMO.BL.Interfaces;
using DBFIRSTDEMO.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

using Microsoft.AspNetCore.Authorization;

namespace DBFIRSTDEMO.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IStudentService _service;
        private readonly IStudentMarkService _markService;
        private readonly TestDbContext _context;

        public HomeController(IStudentService service, IStudentMarkService markService, TestDbContext context)
        {
            _service = service;
            _markService = markService;
            _context = context;
        }//dependency injection

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List(string search = null, int pageIndex = 1)
        {
            ViewData["CurrentFilter"] = search;
            int pageSize = 5;//change the pagesize
            var students = await _service.GetAllAsync(search, pageIndex, pageSize);
            
            if (!string.IsNullOrEmpty(search) && students.Count == 0)
            {
                TempData["Info"] = "Person not found";
            }
            
            return View(students);
        }
        public IActionResult Create()
        {
            ViewBag.Countries = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Countries, "Id", "Name");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Student student)
        {
            try
            {
                if (student.Age < 16)
                {
                    TempData["Error"] = "Stop! You are under 18."; //BUISNESS VALIDATION
                    return View(student);
                }

                if (_service.EmailExists(student.Email))
                {
                    ModelState.AddModelError("Email", "Email already exists");//BUISNESS VALIDATION
                    return View(student);
                }

                if (ModelState.IsValid)
                {
                    _service.Add(student);
                    TempData["Success"] = "Student Created Successfully";
                    return RedirectToAction("List");
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return View(student);
            }

            return View(student);
        }



        public IActionResult Logs()
        {
            var logs = _service.GetLogs();
            return View(logs);
        }

        public IActionResult Details(int id)
        {
            var st = _service.GetById(id);
            if (st == null) return NotFound();
            var marks = _markService.GetByStudentId(id);
            ViewData["Marks"] = marks;
            return View(st);
        }

       
        public IActionResult Edit(int id)
        {
            var student = _service.GetById(id);
            if (student == null)
                return NotFound();

            ViewBag.Countries = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Countries, "Id", "Name");

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_EditPartial", student);
            }

            return View(student);
        }
        [HttpPost]
        public IActionResult Edit(Student student)
        {
            if (ModelState.IsValid)
            {
                _service.Update(student);
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = true, message = "Student Updated Successfully" });
                }
                TempData["Success"] = "Student Updated Successfully";
                return RedirectToAction("List");
            }
            
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_EditPartial", student);
            }
            return RedirectToAction("List");
        }

   


        public IActionResult Delete(int id)
        {
            var st = _service.GetById(id);
            return View(st);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                _service.Delete(id);
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = true, message = "Student Deleted Successfully" });
                }
                TempData["Success"] = "Student Deleted Successfully";
                return RedirectToAction("List");
            }
            catch (Exception ex)
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = false, message = ex.Message });
                }
                TempData["Error"] = ex.Message;
                return RedirectToAction("List");
            }
        }
        [HttpGet]
        public JsonResult GetStatesByCountry(int countryId)
        {
            var states = _context.States
                                .Where(s => s.CountryId == countryId)
                                .Select(s => new { id = s.Id, name = s.Name })
                                .ToList();
            return Json(states);
        }
    }
}
