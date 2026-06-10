using DBFIRSTDEMO.Models;
using System.Collections.Generic;

namespace DBFIRSTDEMO.BL.Interfaces
{
    public interface IStudentMarkService
    {
        List<StudentMark> GetAll();
        List<StudentMark> GetByStudentId(int studentId);
        StudentMark GetById(int id);
        void Add(StudentMark studentMark);
        void Update(StudentMark studentMark);
        void Delete(int id);
    }
}
