using dataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace dataAccess.BusinessLogic
{
  public class EmployBl:IEmploy
    {
        public readonly EmployeeContext _db;
        public EmployBl(EmployeeContext db)
        {
            _db = db;
        }
       
         public async Task<bool> Authenticate(Admin data)
        {
            var res= await _db.Admin.AnyAsync(x=> x.email==data.email && x.password==data.password);
            return res;
        }
        public async Task<bool> AddEmployee(Employee data)
        {
            try
            {
                await _db.Employee.AddAsync(data);
                await _db.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<Employee> GetDetails(int id)
        {
            var res= await _db.Employee.FirstOrDefaultAsync(x=> x.id ==id);
            return res;
        }

        public async Task<List<Employee>> GetEmployees()
        {
            var res= await _db.Employee.AsNoTracking().ToListAsync();
            return res;
        }
    }
}
