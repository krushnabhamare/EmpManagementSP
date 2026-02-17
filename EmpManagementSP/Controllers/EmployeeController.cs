using EmployeeManagement.API.Services.Interfaces;
using EmpManagementSP.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _service;

        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }

        //comment

        [HttpGet]
        public IActionResult GetAll() => Ok(_service.GetAll());

        //comment

        [HttpGet("{id}")]
        public IActionResult GetById(int id) => Ok(_service.GetById(id));

        [HttpPost]
        public IActionResult Add(Employee emp) { _service.Add(emp); return Ok(emp); }


        [HttpPut("{id}")]
        public IActionResult Update(int id, Employee emp) { emp.EmployeeId = id; _service.Update(emp); return Ok(emp); }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id) { _service.Delete(id); return Ok(); }
    }
}
