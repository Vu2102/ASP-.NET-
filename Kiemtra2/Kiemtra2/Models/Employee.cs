using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kiemtra2.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }
        [Required(ErrorMessage ="Vui long nhap ten")]
        [StringLength(200)]
        public string? Name { get; set; }
        [Required(ErrorMessage = "Vui long nhap")]
        [StringLength(200)]
        public string? Position { get; set; }
        [Required(ErrorMessage = "Vui long nhap ten")]
        [Range(0, 1000000, ErrorMessage ="Luong phai nam trong 0-1000000")]
        public decimal Salary { get; set; }
        [ForeignKey("Department")]
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }
    }
}
