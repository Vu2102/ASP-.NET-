using System.ComponentModel.DataAnnotations;

namespace Kiemtra2.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }
        [Required(ErrorMessage = "Vui long nhap ten")]
        [StringLength(200)]
        public string? DepartmentName { get; set; }
        [Required(ErrorMessage = "Vui long nhap")]
        [StringLength(200)]
        public string? Location { get; set; }
        [Required(ErrorMessage = "Vui long nhap")]
        [Range(0, 1000000, ErrorMessage = "Luong phai nam trong 0-1000000")]
        public decimal Budget { get; set; }
        public ICollection<Employee>? Employees { get; set; }
    }
}
