
using System;
using System.Collections.Generic;
using System.Linq;
using EmployeeAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private static readonly List<Employee> employees = new()
        {
            new Employee
            {
                Id = 1,
                Name = "Innama",
                Department = "IT",
                Designation = "Student",
                Salary = 10000
            },
            new Employee
            {
                Id = 2,
                Name = "Hasan",
                Department = "IT",
                Designation = "Student",
                Salary = 10000
            },
            new Employee
            {
                Id = 3,
                Name = "Ariba",
                Department = "IT",
                Designation = "Student",
                Salary = 10000
            }
        };

        // GET: api/Employee
        [HttpGet]
        public ActionResult<List<Employee>> GetEmployees()
        {
            return Ok(employees);
        }

        // GET: api/Employee/1
        [HttpGet("{id}")]
        public ActionResult<Employee> GetEmployeeById(int id)
        {
            var employee = employees.FirstOrDefault(t => t.Id == id);

            if (employee == null)
            {
                return NotFound("Employee not found");
            }

            return Ok(employee);
        }
    }
}
