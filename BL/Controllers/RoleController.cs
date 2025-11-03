using BLL.ModelVM.Role;
using DAL.Entity;
using Microsoft.AspNetCore.Identity;


public class RoleController : Controller
{
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly UserManager<Employee> _userManager;

    public RoleController(RoleManager<IdentityRole> roleManager, UserManager<Employee> userManager)
    {
        _roleManager = roleManager;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var roles = _roleManager.Roles.ToList();

        var roleList = new List<RoleWithCountVm>();

        foreach (var role in roles)
        {
            var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name);
            roleList.Add(new RoleWithCountVm
            {
                Id = role.Id,
                Name = role.Name,
                UserCount = usersInRole.Count
            });
        }

        return View(roleList);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(RoleVm vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        var roleExists = await _roleManager.RoleExistsAsync(vm.Name);
        if (roleExists)
        {
            ModelState.AddModelError("", "Role already exists.");
            return View(vm);
        }

        var result = await _roleManager.CreateAsync(new IdentityRole(vm.Name));

        if (result.Succeeded)
        {
            TempData["SuccessMessage"] = "Role created successfully!";
            return RedirectToAction("Index", "Role"); // or wherever you want to go after creation
        }

        foreach (var error in result.Errors)
            ModelState.AddModelError("", error.Description);

        return View(vm);
    }

    // GET: Role/Delete/{id}
    [HttpGet]
    public async Task<IActionResult> Delete(string id)
    {
        if (string.IsNullOrEmpty(id))
            return NotFound();

        var role = await _roleManager.FindByIdAsync(id);
        if (role == null)
            return NotFound();

        // Show confirmation view
        var model = new RoleWithCountVm
        {
            Id = role.Id,
            Name = role.Name,
            UserCount = (await _userManager.GetUsersInRoleAsync(role.Name)).Count
        };

        return View(model);
    }

    // POST: Role/Delete/{id}
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        if (string.IsNullOrEmpty(id))
            return NotFound();

        var role = await _roleManager.FindByIdAsync(id);
        if (role == null)
            return NotFound();

        // Optionally: check if role has users before deleting
        var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name);
        if (usersInRole.Count > 0)
        {
            TempData["ErrorMessage"] = "Cannot delete role with assigned users.";
            return RedirectToAction("Index");
        }

        var result = await _roleManager.DeleteAsync(role);

        if (result.Succeeded)
        {
            TempData["SuccessMessage"] = "Role deleted successfully!";
        }
        else
        {
            TempData["ErrorMessage"] = string.Join(", ", result.Errors.Select(e => e.Description));
        }

        return RedirectToAction("Index");
    }
}