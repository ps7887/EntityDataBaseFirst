using System.Diagnostics;
using EntityDataBaseFirst.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EntityDataBaseFirst.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly EmployeeContext _context;
        public HomeController(EmployeeContext context)
        {
            _context= context;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult GetAllEmployee()
        {
            List<Employee> empList = _context.Employees.ToList();
            return View(empList);
        }
        public IActionResult Details(int?id)
        {
            if (id != null)
            {
                Employee emp = _context.Employees.FirstOrDefault(e => e.EmployeeId == id);
                if (emp != null)
                {

                    return View(emp);
                }
                else
                {
                    TempData["msg"] = "Employee not found";
                    return RedirectToAction("GetAllEmployee");
                }
            }
            else
            {
                TempData["msg"] = "please provide Emp id to show datails";
                return RedirectToAction("GetAllEmployee");
            }       
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public  ActionResult Create(Employee emp)
        {
            _context.Employees.Add(emp);
            _context.SaveChangesAsync();
            TempData["Success"] = "new employee Add Successfully";
            return RedirectToAction("GetAllEmployee", "Home");
        }
        public ActionResult Edit(int Id)
        {
            var EmployeeId = _context.Employees.Where(x => x.EmployeeId.Equals(Id)).FirstOrDefault();
            if (EmployeeId != null)
            {

                return View(EmployeeId);
            }
            else
            {
                TempData["massage"] = "Employee not found";
                return RedirectToAction("GetAllEmployee");
            }
        }

        [HttpPost]
        public IActionResult Edit(Employee emp)
        {
            var ExestingEmployee= _context.Employees.Where(x => x.EmployeeId.Equals(emp.EmployeeId)).FirstOrDefault();
            if(ExestingEmployee == null)
            {
                return Content(" Envalid Employee Id") ;
            }
            _context.Entry(ExestingEmployee).CurrentValues.SetValues(emp);
            _context.SaveChanges();
            return RedirectToAction("GetAllEmployee");

        }

        public ActionResult Delete(int Id)
        {
            var EmployeeRemove = _context.Employees.Where(x => x.EmployeeId.Equals(Id)).FirstOrDefault();
            if (EmployeeRemove != null)
            {
                return View(EmployeeRemove);
            }
            else
            {
                TempData["massage"] = "Envalid Employee Id";
                return RedirectToAction("GetAllEmployee");
            }
        }

        [HttpPost]
       public IActionResult Delete(Employee emp)
        {
            var EmployeeRemove = _context.Employees.Where(x => x.EmployeeId.Equals(emp.EmployeeId)).FirstOrDefault();
           
            if(EmployeeRemove!=null)
            {
                _context.Employees.Remove(EmployeeRemove);
                _context.SaveChanges();
            }
           
            return RedirectToAction("GetAllEmployee");
            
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
