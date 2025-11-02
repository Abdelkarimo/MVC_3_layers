
using AutoMapper;
using DAL.Entity;

namespace BLL.AutoMapper
{
    public class DomainProfile : Profile
    {
        public DomainProfile() 
        {
            //Employee
            CreateMap<Employee, GetEmployeeVm>().ReverseMap();
            CreateMap<Employee, CreateEmployeeVm>().ReverseMap();



            //Department
            CreateMap<Department, GetDepartmentVm>().ReverseMap();

        }
    }
}
