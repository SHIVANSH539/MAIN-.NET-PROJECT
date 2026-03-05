using DBFIRSTDEMO.BL.Interfaces;
using DBFIRSTDEMO.DAL.Interfaces;
using DBFIRSTDEMO.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DBFIRSTDEMO.BL.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepository _repo;

        public AttendanceService(IAttendanceRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Attendance>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<Attendance> GetByIdAsync(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task AddAsync(Attendance attendance)
        {
            if (await _repo.ExistsAsync(attendance.StudentRoll, attendance.AttendanceDate))
            {
                throw new Exception("Attendance already marked for this student on this date.");
            }

            await _repo.AddAsync(attendance);
        }

        public async Task UpdateAsync(Attendance attendance)
        {
            await _repo.UpdateAsync(attendance);
        }

        public async Task DeleteAsync(int id)
        {
            await _repo.DeleteAsync(id);
        }
    }
}
