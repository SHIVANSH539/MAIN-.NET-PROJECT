using DBFIRSTDEMO.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DBFIRSTDEMO.BL.Interfaces
{
    public interface IAttendanceService
    {
        Task<List<Attendance>> GetAllAsync();
        Task<Attendance> GetByIdAsync(int id);
        Task AddAsync(Attendance attendance);
        Task UpdateAsync(Attendance attendance);
        Task DeleteAsync(int id);
    }
}
