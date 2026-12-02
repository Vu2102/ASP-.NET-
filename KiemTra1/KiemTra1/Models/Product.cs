using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KiemTra1.Models
{
    public class Product
    {
        [Key]
        public int pid { get; set; }
        [Required(ErrorMessage ="Vui long nhap ten")]
        [StringLength(200)]
        public string? pname { get; set; }
        [Range(0, 10000, ErrorMessage ="Gia phai >0 va <10000")]
        public decimal gia { get; set; }
        [Required(ErrorMessage ="Vui long nhap mo ta")]
        [StringLength(500)]
        public string? mota { get; set; }
        [ForeignKey("Category")]
        public int cid { get; set; }
        public Category? Category { get; set; }
    }
}
