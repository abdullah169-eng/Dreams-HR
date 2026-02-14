using AutoMapper;
using Dreams.HR.DAL.Model;
using Dreams.HR.PL.Models.Employee;

namespace Dreams.HR.PL.Mapping.EmployeeMap
{
    public class EmployeeProfile:Profile
    {
        public EmployeeProfile() {
            CreateMap< Employee,EmployeeViewModel>().ReverseMap();
        }
    }
}
