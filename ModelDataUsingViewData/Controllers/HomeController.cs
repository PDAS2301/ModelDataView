using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ModelDataUsingViewData.Models;

namespace ModelDataUsingViewData.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            //Employee emp = new Employee
            //{
            //    EmpId = 101,
            //    EmpName = "Ali",
            //    Designation = "Manager",
            //    Salary = 25000
            //};

            var myEmployee = new List<Employee>
            { 
             new Employee{EmpId = 101, EmpName= "Prem", Designation = "Manager",Salary=25000},
             new Employee{EmpId = 102, EmpName= "Ali", Designation = "Accountant",Salary= 35000},
             new Employee{EmpId = 103, EmpName= "Anum", Designation = "Incharge",Salary= 45000},
             new Employee{EmpId = 104, EmpName= "Kumar", Designation = "Operator",Salary=15000},
             new Employee{EmpId = 105, EmpName= "Preeti", Designation = "Assistant",Salary=55000}
            };

            //ViewData["myEmployee"] = myEmployee;
            //ViewBag.myEmployee = myEmployee;
            TempData["myEmployee"] = myEmployee;


            //ViewData["myEmployee"] = emp;
            //ViewBag.myEmployee = emp;
            //TempData["myEmployee"] = emp;


            return View();

        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
