using Dreams.HR.BLL.Interfaces;
using Dreams.HR.BLL.Repositories;
using Dreams.HR.DAL.Data.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dreams.HR.BLL
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IDepartmentRepository _departmentRepository;
        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            _employeeRepository=new EmployeeRepository(context);
            _departmentRepository=new DepartmentRepository(context);
        }
        public IEmployeeRepository employeeRepository => _employeeRepository;

        public IDepartmentRepository departmentRepository => _departmentRepository;

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
