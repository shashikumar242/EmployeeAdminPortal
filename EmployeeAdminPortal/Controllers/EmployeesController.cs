using EmployeeAdminPortal.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EmployeeAdminPortal.Models.Entities;
using EmployeeAdminPortal.Models;

namespace EmployeeAdminPortal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        public EmployeesController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
       

        [HttpGet]
        public IActionResult GetAllEmployees()
        {
           var allEmployees =  dbContext.Employees.ToList();

            return Ok(allEmployees);


        }

        [HttpGet]
        [Route("{id:guid}")]

        public IActionResult GetEmployeeById(Guid id)
        {
            var Employee = dbContext.Employees.Find(id);

            if(Employee is null)
            {
                return NotFound("There is no Employee with the id");
            }

            return Ok(Employee);
        }

        [HttpPost]
        public IActionResult AddEmployee(AddEmployeeDto addEmployeeDto)
        {
            var employeeEntity = new Employee()
            {
                Name = addEmployeeDto.Name,
                Email = addEmployeeDto.Email,
                Phone = addEmployeeDto.Phone,
                Salary = addEmployeeDto.Salary,

            };


            dbContext.Employees.Add(employeeEntity);
            dbContext.SaveChanges();


            return Ok(employeeEntity);

        }

        [HttpPut]
        [Route("{id:guid}")]
        public IActionResult UpdateEmployee(Guid id, UpdateEmployeeDto updateEmployeeDto)
        {
            var employee = dbContext.Employees.Find(id);

            if(employee is null)
            {
                return NotFound();
            }

            employee.Name = updateEmployeeDto.Name;
            employee.Email = updateEmployeeDto.Email;
            employee.Phone = updateEmployeeDto.Phone;
            employee.Salary = updateEmployeeDto.Salary;

            dbContext.SaveChanges();

            return Ok(employee);

        }


        [HttpDelete]
        [Route("{id:guid}")]

        public IActionResult DeleteEmployee(Guid id)
        {


            var Employee = dbContext.Employees.Find(id);

            if(Employee is null)
            {
                return NotFound();
            }
          

          dbContext.Employees.Remove(Employee);
            dbContext.SaveChanges();


            return Ok(Employee);


        }

    }
}
