


namespace BLL.Service.Abstraction
{
    public interface IDepartmentService
    {
        Response<List<GetDepartmentVm>> GetActiveDepartment();
        Response<List<GetDepartmentVm>> GetNotActiveDepartment();

    }
}
