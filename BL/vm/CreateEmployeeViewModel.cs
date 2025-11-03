namespace PL.vm
{
    public class CreateEmployeeViewModel
    {
        public string? Id { get; set; }
        public string Name { get; set; }
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public decimal Salary { get; set; }
        public string Position { get; set; }
        public string CreatedBy { get; set; }
        public int DeptId { get; set; }

        public IFormFile? ImgFile { get; set; } // for upload
        public string? Img { get; set; }
    }
}
