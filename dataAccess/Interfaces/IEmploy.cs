using dataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dataAccess.Interfaces
{
   public interface IEmploy
    {
        Task<bool> Authenticate(Admin data);
        Task<bool> AddEmployee(Employee data);
        Task<Employee> GetDetails(int id);
        Task<List<Employee>> GetEmployees();

    }
}
