using DBFIRSTDEMO.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DBFIRSTDEMO.DAL.Interfaces
{
    public interface IStudentRepository
    {
        Task<PaginatedList<Student>> GetAllAsync(string search = null, int pageIndex = 1, int pageSize = 10);
        Student GetById(int id);
        void Add(Student student);//INTERFACE DONE HERE 
        void Update(Student student);
        void Delete(int id);

        bool EmailExists(string email);
        List<AuditLog> GetLogs();

    }
}
