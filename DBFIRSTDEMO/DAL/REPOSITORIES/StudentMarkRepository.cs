using DBFIRSTDEMO.DAL.Interfaces;
using DBFIRSTDEMO.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace DBFIRSTDEMO.DAL.Repositories
{
    public class StudentMarkRepository : IStudentMarkRepository
    {
        private readonly TestDbContext _context;

        public StudentMarkRepository(TestDbContext context)
        {
            _context = context;
        }

        public List<StudentMark> GetAll()
        {
            return _context.StudentMarks.ToList();//get marks of all students
        }

        public List<StudentMark> GetByStudentId(int studentId)//get marks of specified student
        {
            return _context.StudentMarks
                                        .Where(m => m.StudentRoll == studentId)
                                        .ToList();
        }

        public StudentMark GetById(int id)
        {
            return _context.StudentMarks
                                        .FirstOrDefault(m => m.Id == id);
        }

        public void Add(StudentMark studentMark)//add student marks
        {
            _context.StudentMarks.Add(studentMark);
            _context.SaveChanges();
        }

        public void Update(StudentMark studentMark)//Update the student Marks
        {
            _context.StudentMarks.Update(studentMark);
            _context.SaveChanges();
        }

        public void Delete(int id)//Delete The student marks
        {
            var mark = GetById(id);
            if (mark != null)
            {
                _context.StudentMarks.Remove(mark);
                _context.SaveChanges();
            }
        }
    }
}
