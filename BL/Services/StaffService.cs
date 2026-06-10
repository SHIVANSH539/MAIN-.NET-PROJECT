using DBFIRSTDEMO.BL.Interfaces;
using DBFIRSTDEMO.DAL.Interfaces;
using DBFIRSTDEMO.Models;
using System.Collections.Generic;
using System.Runtime.Intrinsics.Arm;

namespace DBFIRSTDEMO.BL.Services
{
    public class StaffService : IStaffService
    {
        private readonly IStaffRepository _repo;

        public StaffService(IStaffRepository repo)
        {
            _repo = repo;
        }

        public List<Staff> GetAll()
        {
            return _repo.GetAll();
        }

        public Staff GetById(int id)
        {
            return _repo.GetById(id);
        }
        
        public void Add(Staff staff)
        {
            _repo.Add(staff);
        }

        public void Update(Staff staff)
        {
            _repo.Update(staff);
        }

        public void Delete(int id)
        {
            _repo.Delete(id);
        }
    }
}
