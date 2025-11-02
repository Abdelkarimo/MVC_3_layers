



namespace DAL.Repo.Abstraction
{
    public interface IEmployeeRepo
    {
        //cammand
        bool Add(Employee employee);
        bool Edit(Employee employee);
        bool ToggleStatusRepo(int Id);

        //query
        Employee GetById(int id);
        List<Employee> GetAll(Expression<Func<Employee, bool>>? Filter = null );

    }
}
