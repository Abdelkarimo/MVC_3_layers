namespace PL.vm
{
    public class CreateEmployeeViewModel
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }
        public string Position { get; set; }
        public string CreatedBy { get; set; }
        public int DeptId { get; set; }

        public IFormFile? ImgFile { get; set; } // for upload
        public string? Img { get; set; }
    }
}
