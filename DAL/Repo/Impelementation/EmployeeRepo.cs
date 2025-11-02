
using System.Data;

namespace DAL.Repo.Impelementation
{
    public class EmployeeRepo : IEmployeeRepo
    {
        //private Context Db = new Context();

        private readonly Context Db;

        public EmployeeRepo (Context context)
        {
            this.Db = context;
        }
        public bool Add(Employee employee)
        {
            try
            {
                var result = Db.Employees.Add(employee);
                Db.SaveChanges();
                if (result.Entity.Id > 0 )
                    return true;
                return false;
            }
            catch(Exception) 
            {
                throw;
            }
        }

        public bool Edit(Employee newEmployee)
        {
            try
            {
                var oldEmployee = Db.Employees.Where(emp => emp.Id == newEmployee.Id).FirstOrDefault();
                if (oldEmployee != null)
                {
                    var result = oldEmployee.Update(newEmployee.Name, newEmployee.Salary, "kimo");
                    if (result)
                    {
                        Db.SaveChanges();
                        return true;
                    }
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
                {
                    var result = Db.Employees.Where(Filter).ToList();
                    return result;
                }
                else
                {
                    var result = Db.Employees.ToList();
                    return result;
                }
                    
            }
            catch (Exception) 
            {
                throw;
            }
        }

        public Employee GetById(int id)
        {
            try
            {
                var employee = Db.Employees.FirstOrDefault(emp => emp.Id == id);
                if (employee != null)
                    return employee;
                else
                {
                    throw new Exception("wrong employee id");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public bool ToggleStatusRepo(int ID)
        {
            try
            {
                var oldEmployee = Db.Employees.Where(emp => emp.Id == ID).FirstOrDefault();
                if (oldEmployee != null)
                {
                    var result = oldEmployee.ToggleStatus("kimo");
                    if (result)
                    {
                        Db.SaveChanges();
                        return true;
                    }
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
