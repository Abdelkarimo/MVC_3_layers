
using System.Runtime.InteropServices;

namespace BLL.Service.Abstraction
{
    public interface IEmployeeService
    {
        Response<List<GetEmployeeVm>> GetActiveEmployee();
        Response<List<GetEmployeeVm>> GetNotActiveEmployee();
        Response<CreateEmployeeVm> Create(CreateEmployeeVm vm);
        Response<CreateEmployeeVm> Edit(CreateEmployeeVm vm);

        // delete
        Response<bool> ToggleStatusService(GetEmployeeVm vm);
        Response<CreateEmployeeVm> GetEmployeeById(GetEmployeeVm vm);


    }
}
