using DBFIRSTDEMO.DAL.Interfaces;
using DBFIRSTDEMO.Models;
using System.Collections.Generic;
using System.Linq;

namespace DBFIRSTDEMO.DAL.Repositories
{
    public class StaffRepository : IStaffRepository
    {
        private readonly TestDbContext _context;

        public StaffRepository(TestDbContext context)
        {
            _context = context;
        }

        public List<Staff> GetAll()
        {
            return _context.Staffs.ToList();
        }

        public Staff GetById(int id)
        {
            return _context.Staffs.Find(id);
        }

        public void Add(Staff staff)
        {
            _context.Staffs.Add(staff);
            _context.AuditLogs.Add(new AuditLog
            {
                Message = $"New Staff {staff.Name} added at {System.DateTime.Now}",
                CreatedAt = System.DateTime.Now
            });
            _context.SaveChanges();
        }

        public void Update(Staff staff)
        {
            _context.Staffs.Update(staff);
            _context.AuditLogs.Add(new AuditLog
            {
                Message = $"Staff {staff.Name} was updated at {System.DateTime.Now}",
                CreatedAt = System.DateTime.Now
            });
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var staff = GetById(id);
            if (staff != null)
            {
                _context.Staffs.Remove(staff);
                _context.AuditLogs.Add(new AuditLog
                {
                    Message = $"Staff {staff.Name} deleted at {System.DateTime.Now}",
                    CreatedAt = System.DateTime.Now
                });
                _context.SaveChanges();
            }
        }
    }
}
