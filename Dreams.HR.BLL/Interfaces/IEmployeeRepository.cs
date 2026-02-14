using Dreams.HR.DAL.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dreams.HR.BLL.Interfaces
{
    public interface IEmployeeRepository:IGenericRepository<Employee>
    {
        Task<IEnumerable<Employee>> GetByNameAsync(string name);
    }
}
