using DBFIRSTDEMO.BL.Interfaces;
using DBFIRSTDEMO.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using ClosedXML.Excel;
using System.IO;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace DBFIRSTDEMO.Controllers
{
    [Authorize]
    public class StudentMarkController : Controller
    {
        private readonly IStudentMarkService _service;
        private readonly IStudentService _studentService;

        public StudentMarkController(IStudentMarkService service, IStudentService studentService)
            //Two services are injected here
        {
            _service = service;
            _studentService = studentService;
        }

        public async Task<IActionResult> Index()
        {
            var marks = _service.GetAll();
            var students = await _studentService.GetAllAsync(null, 1, 1000);//get all marks
            var studentNames = students.ToDictionary(s => s.Roll, s => s.Name);//refernce of marks table
            ViewData["StudentNames"] = studentNames;
            return View(marks);
        }

        public async Task<IActionResult> Create()
        {
            // HACK: Fetching page 1 with large size to get "all" students for the dropdown.
            var students = await _studentService.GetAllAsync(null, 1, 1000); 
            ViewData["StudentRoll"] = new SelectList(students, "Roll", "Name");//refernce of marks table
            return View();
        }

        [HttpPost]//save the create button
        public async Task<IActionResult> Create(StudentMark studentMark)
        {
            if (ModelState.IsValid)
            {
                _service.Add(studentMark);
                return RedirectToAction("Index");
            }
            var students = await _studentService.GetAllAsync(null, 1, 1000);
            ViewData["StudentRoll"] = new SelectList(students, "Roll", "Name", studentMark.StudentRoll);
            return View(studentMark);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var studentMark = _service.GetById(id);
            if (studentMark == null) return NotFound();

            var students = await _studentService.GetAllAsync(null, 1, 1000);
            ViewData["StudentRoll"] = new SelectList(students, "Roll", "Name", studentMark.StudentRoll);
            
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_EditPartial", studentMark);
            }
            
            return View(studentMark);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(StudentMark studentMark)
        {
            if (ModelState.IsValid)
            {
                _service.Update(studentMark);
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = true, message = "Updated successfully!" });
                }
                return RedirectToAction("Index");
            }
            var students = await _studentService.GetAllAsync(null, 1, 1000);
            ViewData["StudentRoll"] = new SelectList(students, "Roll", "Name", studentMark.StudentRoll);
            
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_EditPartial", studentMark);
            }
            return View(studentMark);
        }

        public IActionResult Delete(int id)
        {
            var studentMark = _service.GetById(id);
            if (studentMark == null) return NotFound();
            return View(studentMark);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                _service.Delete(id);
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = true, message = "Deleted successfully!" });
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

        public async Task<IActionResult> ExportToExcel() //export to excel button used
        {
            var marks = _service.GetAll();
            var students = await _studentService.GetAllAsync(null, 1, 1000);
            var studentNames = students.ToDictionary(s => s.Roll, s => s.Name);

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Student Marks");
                var currentRow = 1;

                worksheet.Cell(currentRow, 1).Value = "Roll";
                worksheet.Cell(currentRow, 2).Value = "Student Name";
                worksheet.Cell(currentRow, 3).Value = "Subject";
                worksheet.Cell(currentRow, 4).Value = "Marks Obtained";
                worksheet.Cell(currentRow, 5).Value = "Total Marks";
                worksheet.Cell(currentRow, 6).Value = "Percentage";

                // Styling the header
                var headerRange = worksheet.Range(1, 1, 1, 6);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;
                headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                foreach (var item in marks)
                {
                    currentRow++;
                    var pct = item.TotalMarks > 0 ? ((double)item.MarksObtained / (double)item.TotalMarks * 100) : 0;
                    var studentName = studentNames.ContainsKey(item.StudentRoll) ? studentNames[item.StudentRoll] : "Unknown";

                    worksheet.Cell(currentRow, 1).Value = item.StudentRoll;
                    worksheet.Cell(currentRow, 2).Value = studentName;
                    worksheet.Cell(currentRow, 3).Value = item.Subject;
                    worksheet.Cell(currentRow, 4).Value = item.MarksObtained;
                    worksheet.Cell(currentRow, 5).Value = item.TotalMarks;
                    worksheet.Cell(currentRow, 6).Value = pct / 100.0; // Store as fraction
                    worksheet.Cell(currentRow, 6).Style.NumberFormat.Format = "0.0%";
                }

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();

                    return File(
                        content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "StudentMarks.xlsx");
                }
            }
        }

        public async Task<IActionResult> ExportToPdf() //export to pdf button used for exxporting the date there
        {
            var marks = _service.GetAll();
            var students = await _studentService.GetAllAsync(null, 1, 1000);
            var studentNames = students.ToDictionary(s => s.Roll, s => s.Name);

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(1, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10).FontFamily(Fonts.Verdana));

                    page.Header().Text("Student Marks Report")
                        .SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);

                    page.Content().PaddingVertical(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(50);  // Roll
                            columns.RelativeColumn();   // Name
                            columns.RelativeColumn();   // Subject
                            columns.ConstantColumn(80);  // Marks
                            columns.ConstantColumn(80);  // Total
                            columns.ConstantColumn(60);  // %
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(CellStyle).Text("Roll");
                            header.Cell().Element(CellStyle).Text("Student Name");
                            header.Cell().Element(CellStyle).Text("Subject");
                            header.Cell().Element(CellStyle).Text("Marks");
                            header.Cell().Element(CellStyle).Text("Total");
                            header.Cell().Element(CellStyle).Text("%");

                            static IContainer CellStyle(IContainer container)
                            {
                                return container.DefaultTextStyle(x => x.SemiBold())
                                    .PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Black);
                            }
                        });

                        foreach (var item in marks)
                        {
                            var pct = item.TotalMarks > 0 ? ((double)item.MarksObtained / (double)item.TotalMarks * 100) : 0;
                            var studentName = studentNames.ContainsKey(item.StudentRoll) ? studentNames[item.StudentRoll] : "Unknown";

                            table.Cell().Element(ContentStyle).Text(item.StudentRoll.ToString());
                            table.Cell().Element(ContentStyle).Text(studentName);
                            table.Cell().Element(ContentStyle).Text(item.Subject);
                            table.Cell().Element(ContentStyle).Text(item.MarksObtained.ToString("0.##"));
                            table.Cell().Element(ContentStyle).Text(item.TotalMarks.ToString("0.##"));
                            table.Cell().Element(ContentStyle).Text(pct.ToString("F1") + "%");

                            static IContainer ContentStyle(IContainer container)
                            {
                                return container.PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Grey.Lighten2);
                            }
                        }
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Page ");
                        x.CurrentPageNumber();
                    });
                });
            });

            byte[] pdfBytes = document.GeneratePdf();
            return File(pdfBytes, "application/pdf", "StudentMarks.pdf");
        }
    }
}
