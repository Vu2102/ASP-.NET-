using System.ComponentModel.DataAnnotations;

namespace Kiemtra2.Models
{
    public class ViewEmployee
    {
        [Key]
        public int EmployeeId { get; set; }
        public string? Name { get; set; }
        public string? Position { get; set; }
        public decimal Salary { get; set; }
        public string? DepartmentName { get; set; }
    }
}
