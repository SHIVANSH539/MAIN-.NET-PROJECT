using DBFIRSTDEMO.BL.Interfaces;
using DBFIRSTDEMO.DAL.Interfaces;
using DBFIRSTDEMO.Models;
using System.Collections.Generic;

namespace DBFIRSTDEMO.BL.Services
{
    public class StudentMarkService : IStudentMarkService 
    {
        private readonly IStudentMarkRepository _repo;

        public StudentMarkService(IStudentMarkRepository repo)
        {
            _repo = repo;
        }
        //it passes to the repository to maintain the buisness logic flow
        public List<StudentMark> GetAll()
        {
            return _repo.GetAll();
        }

        public List<StudentMark> GetByStudentId(int studentId)
        {
            return _repo.GetByStudentId(studentId);
        }

        public StudentMark GetById(int id)
        {
            return _repo.GetById(id);
        }

        public void Add(StudentMark studentMark)
        {
            _repo.Add(studentMark);
        }

        public void Update(StudentMark studentMark)
        {
            _repo.Update(studentMark);
        }

        public void Delete(int id)
        {
            _repo.Delete(id);
        }
    }
}
