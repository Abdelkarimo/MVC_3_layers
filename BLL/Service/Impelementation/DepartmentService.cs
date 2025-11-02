

namespace BLL.Service.Impelementation
{
    internal class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepo departmentRepo;
        private readonly IMapper mapper;

        public DepartmentService(IDepartmentRepo departmentRepo, IMapper mapper)
        {
            this.departmentRepo = departmentRepo;
            this.mapper = mapper;
        }

        public Response<List<GetDepartmentVm>> GetActiveDepartment()
        {
            try
            {
                var result = departmentRepo.GetAll(dept => dept.IsDeleted == false);
                var mapp = mapper.Map<List<GetDepartmentVm>>(result);
                return new Response<List<GetDepartmentVm>>(mapp, null, false); 

            }
            catch (Exception ex)
            {
                return new Response<List<GetDepartmentVm>>(null, ex.Message, true);  
            }
        }

        public Response<List<GetDepartmentVm>> GetNotActiveDepartment()
        {
            try
            {
                var result = departmentRepo.GetAll(dept => dept.IsDeleted == true);
                var mapp = mapper.Map<List<GetDepartmentVm>>(result);
                return new Response<List<GetDepartmentVm>>(mapp, null, false);

            }
            catch (Exception ex)
            {
                return new Response<List<GetDepartmentVm>>(null, ex.Message, true);
            }
        }
    }
}
