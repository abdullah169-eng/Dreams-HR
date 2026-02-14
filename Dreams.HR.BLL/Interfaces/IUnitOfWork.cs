using System;
using System.Collections.Generic;
using System.Text;

namespace Dreams.HR.BLL.Interfaces
{
    public interface IUnitOfWork
    {
        public IEmployeeRepository employeeRepository { get; }
        public IDepartmentRepository departmentRepository { get; }
        Task<int> SaveChangesAsync();
    }
}
