using DBFIRSTDEMO.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;

namespace DBFIRSTDEMO.BL.Interfaces
{
    public interface IStudentService
    {
        Task<PaginatedList<Student>> GetAllAsync(string search = null, int pageIndex = 1, int pageSize = 10);
        Student GetById(int id);//ABSTRACTION
        void Add(Student student);
        void Update(Student student);
        void Delete(int id);
        List<AuditLog> GetLogs();

        bool EmailExists(string email);

    }
}
