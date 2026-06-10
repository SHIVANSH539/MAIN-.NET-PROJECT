using DBFIRSTDEMO.BL.Interfaces;
using DBFIRSTDEMO.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Threading.Tasks;

namespace DBFIRSTDEMO.Controllers
{
    [Authorize]
    public class AttendanceController : Controller
    {
        private readonly IAttendanceService _attendanceService;
        private readonly IStudentService _studentService;

        public AttendanceController(IAttendanceService attendanceService, IStudentService studentService)
        {
            _attendanceService = attendanceService;
            _studentService = studentService;
        }

        public async Task<IActionResult> Index()
        {
            var attendance = await _attendanceService.GetAllAsync();
            return View(attendance);
        }

        public async Task<IActionResult> Create()
        {
            var students = await _studentService.GetAllAsync(null, 1, 1000);
            ViewBag.Students = new SelectList(students, "Roll", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Attendance attendance)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _attendanceService.AddAsync(attendance);
                    TempData["Success"] = "Attendance marked successfully!";
                    return RedirectToAction("Index");
                }
                else
                {
                    var errors = string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                    TempData["Error"] = "Validation failed: " + errors;
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            var students = await _studentService.GetAllAsync(null, 1, 1000);
            ViewBag.Students = new SelectList(students, "Roll", "Name", attendance.StudentRoll);
            return View(attendance);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var attendance = await _attendanceService.GetByIdAsync(id);
            if (attendance == null) return NotFound();

            var students = await _studentService.GetAllAsync(null, 1, 1000);
            ViewBag.Students = new SelectList(students, "Roll", "Name", attendance.StudentRoll);
            
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_EditPartial", attendance);
            }

            return View(attendance);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Attendance attendance)
        {
            if (ModelState.IsValid)
            {
                await _attendanceService.UpdateAsync(attendance);
                //website can now talk to the server without again refreshing the page
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = true, message = "Attendance updated successfully!" });
                }
                TempData["Success"] = "Attendance updated successfully!";
                return RedirectToAction("Index");
            }
           //json used to fasten the process by sending the data or text to the browser,much smaller than whole page
            var errors = string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success = false, message = "Validation failed: " + errors });
            }
            TempData["Error"] = "Validation failed: " + errors;

            var students = await _studentService.GetAllAsync(null, 1, 1000);
            ViewBag.Students = new SelectList(students, "Roll", "Name", attendance.StudentRoll);

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_EditPartial", attendance);
            }
            return View(attendance);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _attendanceService.DeleteAsync(id);
                return Json(new { success = true, message = "Attendance deleted successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
