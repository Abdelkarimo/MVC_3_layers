

namespace DAL.Entity
{
    public class Department
    {
        protected Department() { }
        public Department(int id, string name)
        {
            Id = id;
            Name = name;
            
        }

        public int Id { get; private set; }
        public string Name { get; private set; }
        public List<Employee> Employees { get; private set; } = new List<Employee>();
        public DateTime CreatedOn { get; private set; } = DateTime.UtcNow;
        public DateTime? DeletedOn { get; private set; }
        public DateTime? UpdatedOn { get; private set; }
        public string? CreatedBy { get; private set; }
        public string? UpdatedBy { get; private set; }
        public string? DeletedBy { get; private set; }
        public bool IsDeleted { get; private set; } = false;

        public bool Update(string name,  string userModefied)
        {
            if (IsDeleted)
            {
                return false;
            }
            if (!userModefied.IsNullOrEmpty())
            {
                Name = name;
                UpdatedBy = userModefied;
                UpdatedOn = DateTime.UtcNow;
            }
            else
            {
                throw new SecurityTokenException("User modefied is required");
            }

            return true;
        }

        public bool ToggleStatus(string userModefied)
        {
            if (IsDeleted)
            {
                return false;
            }
            if (!userModefied.IsNullOrEmpty())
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
