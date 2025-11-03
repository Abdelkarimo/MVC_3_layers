
using System.Globalization;

namespace BLL.ModelVM.Account
{
    public class RegisterEmployeeVm
    {
        public string Name { get; set; }
        public string Position { get; set; }
        public int DeptId { get; set; }
        public string? Email { get; set; }
        public string? userName { get; set; }
        public string? Password { get; set; }

    }
}
