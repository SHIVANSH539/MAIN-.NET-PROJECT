using DBFIRSTDEMO.BL.Interfaces;
using DBFIRSTDEMO.DAL.Interfaces;
using DBFIRSTDEMO.Models;
using NuGet.Protocol.Core.Types;
using System.Collections.Generic;

namespace DBFIRSTDEMO.BL.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;
        private readonly IStudentMarkRepository _markRepo;

        public StudentService(IStudentRepository repo, IStudentMarkRepository markRepo)
        {
            _repo = repo;
            _markRepo = markRepo;
        }//dependency injection

        public async Task<PaginatedList<Student>> GetAllAsync(string search = null, int pageIndex = 1, int pageSize = 10)
        {
            return await _repo.GetAllAsync(search, pageIndex, pageSize);
        }
        public List<AuditLog> GetLogs()
        {
            return _repo.GetLogs();
        }

        public Student GetById(int id)
        {
            return _repo.GetById(id);
        }

        public void Add(Student student)
        {
            try
            {
                if (student.Age < 18)
                    throw new Exception("Only students aged 18 years or above are allowed.");  ///only people above 18 years should be allowed

                _repo.Add(student);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        public void Update(Student student)
        {
            _repo.Update(student);
        }

        public void Delete(int id)
        {
            var marks = _markRepo.GetByStudentId(id);
            if (marks != null && marks.Count > 0)
            {
                throw new Exception("Cannot delete student because they have associated marks. Please delete the marks first.");
            }
            _repo.Delete(id);
        }
        public bool EmailExists(string email)
        {
            return _repo.EmailExists(email);//for email exists
        }

    }
}
