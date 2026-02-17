using EmployeeManagement.API.Repositories.Interfaces;
using EmpManagementSP.Data;
using EmpManagementSP.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace EmployeeManagement.API.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly EmployeeManagementContext _context;

        public EmployeeRepository(EmployeeManagementContext context)
        {
            _context = context;
        }

        // Get all employees
        public List<Employee> GetAll()
        {
            return _context.Employees
                .FromSqlRaw("EXEC sp_Employee_CRUD @Flag = 5")
                .ToList();
        }

        // Get employee by Id
        public Employee GetById(int id)
        {
               return _context.Employees
                .FromSqlRaw("EXEC sp_Employee_CRUD @Flag = 4, @Id = {0}", id)
                .AsEnumerable()
                .FirstOrDefault();
        }

        // Add new employee
        public void Add(Employee emp)
        {
            _context.Database.ExecuteSqlRaw(
                "EXEC sp_Employee_CRUD @Flag = 1, @Name = {0}, @JobRole = {1}",
                emp.Name, emp.JobRole
            );
        }

        // Update employee
        public void Update(Employee emp)
        {
            _context.Database.ExecuteSqlRaw(
                "EXEC sp_Employee_CRUD @Flag = 2, @Id = {0}, @Name = {1}, @JobRole = {2}",
                emp.EmployeeId, emp.Name, emp.JobRole
            );
        }

        // Delete employee
        public void Delete(int id)
        {
            _context.Database.ExecuteSqlRaw(
                "EXEC sp_Employee_CRUD @Flag = 3, @Id = {0}", id
            );
        }
    }
}
