using EmployeeAdminPortal.Data;
using EmployeeAdminPortal.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAdminPortal.Controllers
{
    //Localhost:1234/api/Employees
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public EmployeesController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult GetAllEmployees() 
        {
           var allEmployees = _db.employees.ToList();
           return Ok(allEmployees);
        }

        [HttpGet]
        [Route("{id:guid}")]
        public IActionResult GetEmployeeById(Guid id)
        {
            var employee = _db.employees.Find(id);

            if(employee == null)
            {
                return NotFound();
            }

            return Ok(employee);
        }

        [HttpPost]
        public IActionResult AddEmployee(Employee employee)
        {
         _db.employees.Add(employee);
         _db.SaveChanges();

          return Ok(employee);

        }

        [HttpPut]
        [Route("{id:Guid}")]
        public IActionResult UpdateEmployee(Guid id , Employee employee)
        {
            var emp = _db.employees.Find(id);

            if(emp == null)
            {
                return NotFound();
            }

            _db.employees.Update(emp);
            _db.SaveChanges();
            return Ok(employee);


        }

        [HttpDelete]

        [Route("{id:Guid}")]
        public IActionResult DeleteEmployee(Guid id) 
        {
            var emp = _db.employees.Find(id);

            if (emp == null)
            {
                return NotFound();
            }

            _db.employees.Remove(emp);
            _db.SaveChanges();
            return Ok();
        }
       
    }
}
