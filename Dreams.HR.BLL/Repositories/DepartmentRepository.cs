using Dreams.HR.BLL.Interfaces;
using Dreams.HR.DAL.Data.Contexts;
using Dreams.HR.DAL.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dreams.HR.BLL.Repositories
{
    public class DepartmentRepository : GenericRepository<Department>, IDepartmentRepository
    {
        public DepartmentRepository(AppDbContext appDbcontext) : base(appDbcontext)
        {
        }
    }
}
