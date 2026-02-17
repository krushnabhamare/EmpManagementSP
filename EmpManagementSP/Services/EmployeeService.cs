using EmployeeManagement.API.Repositories.Interfaces;
using EmployeeManagement.API.Services.Interfaces;
using EmpManagementSP.Models;
using System.Collections.Generic;

namespace EmployeeManagement.API.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repo;

        public EmployeeService(IEmployeeRepository repo)
        {
            _repo = repo;
        }

        public List<Employee> GetAll() => _repo.GetAll();
        public Employee GetById(int id) => _repo.GetById(id);
        public void Add(Employee emp) => _repo.Add(emp);
        public void Update(Employee emp) => _repo.Update(emp);
        public void Delete(int id) => _repo.Delete(id);
    }
}
