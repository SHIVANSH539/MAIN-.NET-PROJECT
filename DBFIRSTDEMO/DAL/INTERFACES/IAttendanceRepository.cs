using DBFIRSTDEMO.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DBFIRSTDEMO.DAL.Interfaces
{
    public interface IAttendanceRepository
    {
        Task<List<Attendance>> GetAllAsync();
        Task<Attendance> GetByIdAsync(int id);
        Task<List<Attendance>> GetByStudentRollAsync(int roll);
        Task AddAsync(Attendance attendance);
        Task UpdateAsync(Attendance attendance);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int roll, DateTime date);
    }
}
