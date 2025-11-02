





using DAL.Entity;

namespace BLL.Service.Impelementation
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepo employee;
        private readonly IMapper mapper;

        public EmployeeService(IEmployeeRepo employeeRepo, IMapper mapper)
        {
            this.employee = employeeRepo;
            this.mapper = mapper;
        }
        public Response<List<GetEmployeeVm>> GetActiveEmployee()
        {
            try
            {
                var result = employee.GetAll(emp => emp.IsDeleted == false);
                // map the result
                //List<GetEmployeeVm> mapp = new List<GetEmployeeVm>();
                //foreach (var vm in result)
                //{
                //    mapp.Add(new GetEmployeeVm() {Id = vm.Id, Name = vm.Name });
                //}
                var mapp = mapper.Map<List<GetEmployeeVm>>(result);

                return new Response<List<GetEmployeeVm>>(mapp, null, false);

            }
            catch (Exception ex)
            {
                return new Response<List<GetEmployeeVm>>(null, ex.Message, true);
            }
        }

        public Response<List<GetEmployeeVm>> GetNotActiveEmployee()
        {
            try
            {
                var result = employee.GetAll(emp => emp.IsDeleted == true);
                // map the result
                List<GetEmployeeVm> mapp = new List<GetEmployeeVm>();
                foreach (var vm in result)
                {
                    mapp.Add(new GetEmployeeVm() { Id = vm.Id, Name = vm.Name });
                }

                return new Response<List<GetEmployeeVm>>(mapp, null, false);

            }
            catch (Exception ex)
            {
                return new Response<List<GetEmployeeVm>>(null, ex.Message, true);
            }
        }

        public Response<CreateEmployeeVm> Create(CreateEmployeeVm vm)
        {
            try
            {
                var mapp = mapper.Map<Employee>(vm);
                var result = employee.Add(mapp);
                if (result)
                    return new Response<CreateEmployeeVm>(vm, null, false);

                return new Response<CreateEmployeeVm>(vm, "there is a problem in saving data", true);

            }
            catch (Exception ex)
            {
                return new Response<CreateEmployeeVm>(vm, ex.Message, true);
            }
        }

        public Response<CreateEmployeeVm> GetEmployeeById(GetEmployeeVm vm)
        {
            try
            {
                var result = employee.GetById(vm.Id);
                var mapp = mapper.Map<CreateEmployeeVm>(result);
                if (mapp != null)
                    return new Response<CreateEmployeeVm>(mapp, null, false);

                return new Response<CreateEmployeeVm>(mapp, "there is a problem in saving data", true);

            }
            catch (Exception ex)
            {
                return new Response<CreateEmployeeVm>(null, ex.Message, true);
            }
        }

        public Response<bool> ToggleStatusService(GetEmployeeVm vm)
        {
            return new Response<bool>(employee.ToggleStatusRepo(vm.Id), null, false);
        }

        public Response<CreateEmployeeVm> Edit(CreateEmployeeVm vm)
        {
            try
            {
                if (vm == null)
                    return new Response<CreateEmployeeVm>(vm, "Invalid employee data", true);

                // Map ViewModel → Entity
                var entity = mapper.Map<Employee>(vm);

                
                // Call repository
                var isSuccess = employee.Edit(entity);

                if (!isSuccess)
                    return new Response<CreateEmployeeVm>(vm, "There was a problem saving the data", true);

                return new Response<CreateEmployeeVm>(vm, "Employee updated successfully", false);
            }
            catch (Exception ex)
            {
                // Log error here if you have a logging service
                return new Response<CreateEmployeeVm>(vm, ex.Message, true);
            }
        }

    }
}
