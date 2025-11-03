

namespace DAL.Repo.Abstraction
{
    public interface IEmployeeRepo
    {
        //cammand
        bool Add(Employee employee);
        bool Edit(Employee employee);
        bool ToggleStatusRepo(string Id);

        //query
        Employee GetById(string id);
        List<Employee> GetAll(Expression<Func<Employee, bool>>? Filter = null );

    }
}
