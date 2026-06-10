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
        private readonly IAttendanceRepository _attendanceRepo;

        public StudentService(IStudentRepository repo, IStudentMarkRepository markRepo, IAttendanceRepository attendanceRepo)
        {
            _repo = repo;
            _markRepo = markRepo;
            _attendanceRepo = attendanceRepo;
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
            // Check for student marks
            var marks = _markRepo.GetByStudentId(id);
            if (marks != null && marks.Count > 0)
            {
                throw new Exception("Cannot delete student because they have associated marks. Please delete the marks first.");
            }

            // Check for attendance records
            var attendanceRecords = _attendanceRepo.GetByStudentRollAsync(id).Result; // Using .Result since Delete is synchronous but repo is async
            if (attendanceRecords != null && attendanceRecords.Count > 0)
            {
                throw new Exception("Cannot delete student because they have associated attendance records. Please delete the attendance records first.");
            }

            _repo.Delete(id);
        }
        public bool EmailExists(string email)
        {
            return _repo.EmailExists(email);//for email exists
        }

    }
}
