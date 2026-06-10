using DBFIRSTDEMO.DAL.Interfaces;
using DBFIRSTDEMO.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DBFIRSTDEMO.DAL.Repositories
{
    public class AttendanceRepository : IAttendanceRepository
    {
        private readonly TestDbContext _context;

        public AttendanceRepository(TestDbContext context)
        {
            _context = context;
        }

        public async Task<List<Attendance>> GetAllAsync()
        {
            return await _context.Attendances
                                 .Include(a => a.Student)
                                 .OrderByDescending(a => a.AttendanceDate)
                                 .ToListAsync();
        }

        public async Task<Attendance> GetByIdAsync(int id)
        {
            return await _context.Attendances
                                 .Include(a => a.Student)
                                 .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<List<Attendance>> GetByStudentRollAsync(int roll)
        {
            return await _context.Attendances
                                 .Where(a => a.StudentRoll == roll)
                                 .OrderByDescending(a => a.AttendanceDate)
                                 .ToListAsync();
        }

        public async Task AddAsync(Attendance attendance)
        {
            await _context.Attendances.AddAsync(attendance);
            
            await _context.AuditLogs.AddAsync(new AuditLog
            {
                Message = $"Attendance marked for Student Roll {attendance.StudentRoll} as {attendance.Status} for date {attendance.AttendanceDate.ToShortDateString()}",
                CreatedAt = DateTime.Now
            });

            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Attendance attendance)
        {
            _context.Attendances.Update(attendance);

            await _context.AuditLogs.AddAsync(new AuditLog
            {
                Message = $"Attendance updated for Student Roll {attendance.StudentRoll} on {attendance.AttendanceDate.ToShortDateString()}",
                CreatedAt = DateTime.Now
            });

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var attendance = await GetByIdAsync(id);
            if (attendance != null)
            {
                _context.Attendances.Remove(attendance);

                await _context.AuditLogs.AddAsync(new AuditLog
                {
                    Message = $"Attendance deleted for Student Roll {attendance.StudentRoll} on {attendance.AttendanceDate.ToShortDateString()}",
                    CreatedAt = DateTime.Now
                });

                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int roll, DateTime date)
        {
            return await _context.Attendances.AnyAsync(a => a.StudentRoll == roll && a.AttendanceDate.Date == date.Date);
        }
    }
}
