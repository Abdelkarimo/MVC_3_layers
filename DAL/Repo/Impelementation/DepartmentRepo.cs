


using DAL.Entity;
using System.Linq;

namespace DAL.Repo.Impelementation
{
    public class DepartmentRepo : IDepartmentRepo
    {
        private readonly Context Db;

        public DepartmentRepo(Context context)
        {
            this.Db = context;
        }
        public bool Add(Department department)
        {
            try
            {
                var result = Db.Departments.Add(department);
                Db.SaveChanges();
                if (result.Entity.Id > 0)
                    return true;
                return false;

            }
            catch (Exception)
            {
                throw;
            }
        }

        public bool Edit(Department newDepartment)
        {
            try
            {
                var oldDepartment = Db.Departments.Where(dept => dept.Id == newDepartment.Id).FirstOrDefault();
                if (oldDepartment != null)
                {
                    var result = oldDepartment.Update(newDepartment.Name, "kimo");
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

        public List<Department> GetAll(Expression<Func<Department, bool>>? Filter = null)
        {
            try
            {
                if (Filter != null)
                {
                    var result = Db.Departments.Where(Filter).ToList();
                    return result;
                }
                else
                {
                    var result = Db.Departments.ToList();
                    return result;
                }

            }
            catch (Exception)
            {
                throw;
            }
        }

        public Department GetById(int id)
        {
            try
            {
                var dept = Db.Departments.FirstOrDefault(emp => emp.Id == id);
                if (dept != null)
                    return dept;
                else
                {
                    throw new Exception("wrong dept id");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public bool ToggleStatus(int Id)
        {
            try
            {
                var oldDepartment = Db.Departments.Where(dept => dept.Id == Id).FirstOrDefault();
                if (oldDepartment != null)
                {
                    var result = oldDepartment.ToggleStatus("kimo");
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
