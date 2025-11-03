
using Microsoft.AspNetCore.Identity;

namespace DAL.Repo.Impelementation
{
    public class EmployeeRepo : IEmployeeRepo
    {
        private readonly Context Db;
        private readonly UserManager<Employee> userManager;

        public EmployeeRepo(Context context, UserManager<Employee> userManager)
        {
            this.Db = context;
            this.userManager = userManager;
        }

        public bool Add(Employee employee)
        {

            try
            {
                var result = userManager.CreateAsync(employee, employee.Password)
                                        .GetAwaiter()
                                        .GetResult();
                return result.Succeeded;
            }
            catch (Exception)
            {
                // Optionally log exception here
                throw;
            }
        }

        public bool Edit(Employee newEmployee)
        {
            try
            {
                var oldEmployee = Db.Users.FirstOrDefault(emp => emp.Id == newEmployee.Id);
                if (oldEmployee != null)
                {
                    oldEmployee.UserName = newEmployee.UserName;
                    oldEmployee.Email = newEmployee.Email;
                    oldEmployee.PhoneNumber = newEmployee.PhoneNumber;

                    var task = userManager.UpdateAsync(oldEmployee);
                    task.Wait();
                    var result = task.Result;

                    if (result.Succeeded)
                        return true;
                }
                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Employee> GetAll(Expression<Func<Employee, bool>>? Filter = null)
        {
            try
            {
                if (Filter != null)
                    return Db.Users.Where(Filter).ToList();
                else
                    return Db.Users.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Employee GetById(string id)
        {
            try
            {
                var employee = Db.Users.FirstOrDefault(emp => emp.Id == id);
                if (employee != null)
                    return employee;
                else
                    throw new Exception("wrong employee id");
            }
            catch (Exception)
            {
                throw;
            }
        }

        public bool ToggleStatusRepo(string ID)
        {
            try
            {
                var oldEmployee = Db.Users.FirstOrDefault(emp => emp.Id == ID);
                if (oldEmployee != null)
                {
                    // Example toggle: lock/unlock account
                    oldEmployee.LockoutEnabled = !oldEmployee.LockoutEnabled;

                    var task = userManager.UpdateAsync(oldEmployee);
                    task.Wait();
                    var result = task.Result;

                    if (result.Succeeded)
                        return true;
                }
                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
