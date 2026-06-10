using DBFIRSTDEMO.BL.Interfaces;
using DBFIRSTDEMO.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace DBFIRSTDEMO.Controllers
{
    [Authorize]
    public class StaffController : Controller
    {
        private readonly IStaffService _service;

        public StaffController(IStaffService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            var staff = _service.GetAll();
            return View(staff);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Staff staff)
        {
            if (ModelState.IsValid)
            {
                _service.Add(staff);
                return RedirectToAction("Index");
            }
            return View(staff);
        }

        public IActionResult Edit(int id)
        {
            var staff = _service.GetById(id);
            if (staff == null) return NotFound();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_EditPartial", staff);
            }

            return View(staff);
        }

        [HttpPost]
        public IActionResult Edit(Staff staff)
        {
            if (ModelState.IsValid)
            {
                _service.Update(staff);
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = true, message = "Staff Updated Successfully" });
                }
                return RedirectToAction("Index");
            }

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_EditPartial", staff);
            }
            return View(staff);
        }

        public IActionResult Details(int id)
        {
            var staff = _service.GetById(id);
            if (staff == null) return NotFound();
            return View(staff);
        }

        public IActionResult Delete(int id)
        {
            var staff = _service.GetById(id);
            if (staff == null) return NotFound();
            return View(staff);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                _service.Delete(id);
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = true, message = "Staff Deleted Successfully" });
                }
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = false, message = ex.Message });
                }
                return RedirectToAction("Index");
            }
        }
    }
}
