
using DAL.Entity;

namespace DAL.Repo.Abstraction
{
    public interface IDepartmentRepo
    {
        //cammand
        bool Add(Department department);
        bool Edit(Department department);
        bool ToggleStatus(int Id);

        //query
        Department GetById(int id);
        List<Department> GetAll(Expression<Func<Department, bool>>? Filter = null);
    }
}
