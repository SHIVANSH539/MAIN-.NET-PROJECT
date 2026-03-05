using DBFIRSTDEMO.Models;
using System.Collections.Generic;

namespace DBFIRSTDEMO.DAL.Interfaces
{
    public interface IStudentMarkRepository
    {
        List<StudentMark> GetAll();
        List<StudentMark> GetByStudentId(int studentId);
        StudentMark GetById(int id);
        void Add(StudentMark studentMark);
        void Update(StudentMark studentMark);
        void Delete(int id);
    }
}
