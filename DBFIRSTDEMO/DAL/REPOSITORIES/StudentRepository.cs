using DBFIRSTDEMO.DAL.Interfaces;
using DBFIRSTDEMO.Models;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol.Core.Types;
using System.Collections.Generic;
using System.Linq;

namespace DBFIRSTDEMO.DAL.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly TestDbContext _context;

        public StudentRepository(TestDbContext context)//talks to the database
        {
            _context = context;
        }

        public async Task<PaginatedList<Student>> GetAllAsync(string search = null, int pageIndex = 1, int pageSize = 10)//skip and take
        {
            var query = _context.Students
                                .Include(s => s.Country)
                                .Include(s => s.State)
                                .AsQueryable();

            if (!string.IsNullOrEmpty(search)) 
            {
                query = query.Where(s => s.Name.Contains(search)); //if user something to find in the page|| s.Email.Contains(search));
            }

            return await PaginatedList<Student>.CreateAsync(query.OrderBy(s => s.Roll), pageIndex, pageSize);
        }
        public List<AuditLog> GetLogs()
        {
            return _context.AuditLogs
                           .ToList();
        }
       

        public Student GetById(int id)
        {
            return _context.Students
                           .Include(s => s.Country)
                           .Include(s => s.State)
                           .FirstOrDefault(s => s.Roll == id);
        }
        
        public void Add(Student student)//INference class
        {
            student.Roll = 0;

            _context.Students.Add(student);

            _context.AuditLogs.Add(new AuditLog
            {
                Message = $"New Student {student.Name} enrolled at {DateTime.Now}", //FOR AUDITTABLE
                CreatedAt = DateTime.Now
            });

            _context.SaveChanges();
        }

        public void Update1(Student student)
        {
            _context.Students.Update(student);

            _context.AuditLogs.Add(new AuditLog
            {
                Message = $"Student {student.Name} was updated at {DateTime.Now}",
                CreatedAt = DateTime.Now
            });

            _context.SaveChanges();
        }



        public bool EmailExists(string email)//for checking email exists
        {
            return _context.Students.Any(s => s.Email == email);
        }


        public void Update(Student student)
        {
            _context.Students.Update(student);
            _context.AuditLogs.Add(new AuditLog
            {
                Message = $"Student {student.Name} was updated at {DateTime.Now}",//for updating the edit student timestamp
                CreatedAt = DateTime.Now
            });
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var student = GetById(id); 
            if (student != null)
            {
                _context.Students.Remove(student);
                _context.AuditLogs.Add(new AuditLog
                {
                    Message = $"Student {student.Name} deleted at {DateTime.Now}",//for updating the deleted student timestamp
                    CreatedAt = DateTime.Now
                });
                _context.SaveChanges();
            }
        }
    }
}
