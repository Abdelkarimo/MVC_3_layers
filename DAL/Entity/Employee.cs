using System.ComponentModel.DataAnnotations.Schema;


namespace DAL.Entity
{
    public class Employee
    {
        protected Employee() { }
        public Employee(string name, string position, decimal salary,int deptId ,string? createOnUser = "kimo")
        {
            Name = name;
            Position = position;
            Salary = salary;
            CreatedBy = createOnUser;
            this.DeptId = deptId;
        }

        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Position { get; private set; }
        public decimal Salary { get; private set; }
        public DateTime CreatedOn { get; private set; } = DateTime.UtcNow;
        public DateTime? DeletedOn { get; private set; }
        public DateTime? UpdatedOn { get; private set; }
        public string ? CreatedBy { get; private set; }
        public string ? UpdatedBy { get; private set; }
        public string ? DeletedBy { get; private set; }
        public string? Img { get; set; }
        public bool IsDeleted { get; private set; } = false;
        [ForeignKey(nameof (Department))]
        public int ? DeptId { get; private set; }
        public Department? Department { get; private set; }
        public bool Update(string name, decimal salary, string userModefied)
        {
            if (IsDeleted)
            {
                return false;
            }
            if (!string.IsNullOrEmpty(userModefied))
            {
                Name = name;
                Salary = salary;
                UpdatedBy = userModefied;
                UpdatedOn = DateTime.UtcNow;
            }
            else {
                throw new SecurityTokenException("User modefied is required");
            }

            return true;
        }

        public bool ToggleStatus( string userModefied)
        {
            if (IsDeleted)
            {
                return false;
            }
            if (!string.IsNullOrEmpty(userModefied))
            {
                IsDeleted = !IsDeleted;
                DeletedBy = userModefied;
                DeletedOn = DateTime.UtcNow;
            }
            else
            {
                throw new SecurityTokenException("User modefied is required");
            }
            return true;
        }

    }
}
