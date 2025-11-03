
using Microsoft.AspNetCore.Authorization;
using PL.vm;

namespace BL.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService employeeService;
        private readonly IDepartmentService departmentService;
        // we call the interface to be with SOLID
        // dependancy unjection 
        public EmployeeController(IEmployeeService employeeService, IDepartmentService departmentService)
        {
            this.employeeService = employeeService;
            this.departmentService = departmentService;
        }

        [Authorize]
        public IActionResult Index()
        {
            var DeptResponse = departmentService.GetActiveDepartment();
            ViewBag.departments = DeptResponse.IsHaveErrorOrNo ? new List<GetDepartmentVm>() : DeptResponse.result;


            var result = employeeService.GetActiveEmployee();

            return View(result);
        }



        [HttpGet]
        public IActionResult Create()
        {
            var response = departmentService.GetActiveDepartment();
            ViewBag.departments = response.IsHaveErrorOrNo ? new List<GetDepartmentVm>() : response.result;
            return View();
        }

        [HttpPost]
        public IActionResult Create(CreateEmployeeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var response = departmentService.GetActiveDepartment();
                ViewBag.departments = response.IsHaveErrorOrNo ? new List<GetDepartmentVm>() : response.result;
                
            }

            string imgName = null;
            if (model.ImgFile != null)
            {
                imgName = PL.Helpers.Upload.UploadFile("images", model.ImgFile);
            }

            var employeeVm = new CreateEmployeeVm
            {
                Name = model.Name,
                Salary = model.Salary,
                Position = model.Position,
                CreatedBy = model.CreatedBy,
                DeptId = model.DeptId,
                Img = imgName,
                UserName = model.UserName,
                Email = model.Email,
                Password = model.Password,
                Id = Guid.NewGuid().ToString(),
            };

            employeeService.Create(employeeVm);
            return RedirectToAction(nameof(Index));
        }
        //delete
        public IActionResult Delete(GetEmployeeVm model)
        {
        
                var response = employeeService.ToggleStatusService(model);
                               
     
            return RedirectToAction(nameof(Index));
        }

        // display
 
        public IActionResult Details(GetEmployeeVm vm)
        {

            var DeptResponse = departmentService.GetActiveDepartment();
            ViewBag.departments = DeptResponse.IsHaveErrorOrNo ? new List<GetDepartmentVm>() : DeptResponse.result;


            var response = employeeService.GetEmployeeById(vm);
            
            if (response.IsHaveErrorOrNo)
            {
                return View(new CreateEmployeeVm());
            }

            return View(response.result);
        }

        [HttpGet]
        public IActionResult Edit(GetEmployeeVm vm)
        {
            var deptResponse = departmentService.GetActiveDepartment();
            ViewBag.departments = deptResponse.IsHaveErrorOrNo
                ? new List<GetDepartmentVm>()
                : deptResponse.result;

            var response = employeeService.GetEmployeeById(vm);
            if (response.IsHaveErrorOrNo)
            {
                return View(new CreateEmployeeViewModel());
            }

            // 🔁 map manually between layers
            var model = new CreateEmployeeViewModel
            {
                Id = response.result.Id,
                Name = response.result.Name,
                Salary = response.result.Salary,
                Position = response.result.Position,
                DeptId = response.result.DeptId,
                Img = response.result.Img
            };

            return View(model);
        }


        [HttpPost]
        public IActionResult Edit(CreateEmployeeViewModel model)
        {
            
            if (!ModelState.IsValid)
            {
                var deptResponse = departmentService.GetActiveDepartment();
                ViewBag.departments = deptResponse.IsHaveErrorOrNo ? new List<GetDepartmentVm>() : deptResponse.result;
                return View(model);
            }

            string imgName = model.Img; // keep old image if not updated
            if (model.ImgFile != null)
            {
                imgName = PL.Helpers.Upload.UploadFile("images", model.ImgFile);
            }

            var employeeVm = new CreateEmployeeVm
            {
                Id = model.Id,
                Name = model.Name,
                Salary = model.Salary,
                Position = model.Position,
                CreatedBy = "kimo",
                DeptId = model.DeptId,
                Img = imgName
            };

            var response = employeeService.Edit(employeeVm);
            if (response.IsHaveErrorOrNo)
            {
                var deptResponse = departmentService.GetActiveDepartment();
                ViewBag.departments = deptResponse.IsHaveErrorOrNo ? new List<GetDepartmentVm>() : deptResponse.result;
                ModelState.AddModelError("", response.errorMessage);
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }



    }

}
