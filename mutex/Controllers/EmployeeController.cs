using dataAccess.Interfaces;
using dataAccess.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace mutex.Controllers
{
    public class EmployeeController : Controller
    {
        public readonly IEmploy _iemploy;
        public EmployeeController(IEmploy iemploy)
        {
            _iemploy = iemploy;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(Admin data)
        {
            if (ModelState.IsValid)
            {
                var res = new dataAccess.Models.Admin
                {
                    email = data.email,
                    password = data.password
                };
                var result = await _iemploy.Authenticate(res);
                if (result)
                {
                    return RedirectToAction("show");
                }
                return View();
            }
            else
            {
                return View();
            }
        }
        [HttpGet]
        public async Task<IActionResult> show() { 
           var res=await _iemploy.GetEmployees();
            return View(res);
        }
        [HttpGet]

        public async Task<IActionResult> moreDetails(int id)
        {
            var res= await _iemploy.GetDetails(id);
            return View(res);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Employee data)
        {
            await _iemploy.AddEmployee(data);
            return RedirectToAction("show");
        }

    }
}
