using BLL.ModelVM.Account;
using DAL.Entity;
using Microsoft.AspNetCore.Identity;
using System.Data;


namespace PL.Controllers
{
    public class AccountController : Controller
    {

        private readonly UserManager<Employee> userManger;
        private readonly IDepartmentService departmentService;
        private readonly SignInManager<Employee> signInManager;

        public AccountController(UserManager<Employee> userManger, SignInManager<Employee> signInManager, IDepartmentService departmentService)
        {
            this.userManger = userManger;
            this.departmentService = departmentService;
            this.signInManager = signInManager;
        }


        [HttpGet]
        public async Task<IActionResult> Register()
        {
            var deptResponse = departmentService.GetActiveDepartment();
            ViewBag.departments = deptResponse.result;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterEmployeeVm model)
        {
            var user = new Employee (model.Name, model.Position, model.DeptId )     
            {
                UserName = model.userName,
                Email = model.Email
            };

            var result = await userManger.CreateAsync(user, model.Password);
            
            if (result.Succeeded)
            {
                var IsHaveRole = await userManger.IsInRoleAsync(user, "Admin");
                if (!IsHaveRole)
                {
                    var resultrole = await userManger.AddToRoleAsync(user, "User");
  

                }
                return RedirectToAction("Login");
            }
            else
            {
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError("Password", item.Description);
                }
            }
            return View();
        }

        public async Task<IActionResult> LogOff()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Login");

        }


        [HttpGet]
        public async Task<IActionResult> Login ()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Login(LoginVm model)
        {
            var result = await signInManager.PasswordSignInAsync(model.userName, model.Password, model.RememberMe, false);

            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ModelState.AddModelError("", "Invalid UserName Or Password");

            }
            return View();
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
