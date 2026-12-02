using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ontapkt2.Models
{
    public class Product
    {
        [Key]
        public int pid { get; set; }
        [Required(ErrorMessage ="Vui long nhap ten")]
        [StringLength(200)]
        public string? pname { get; set; }
        [Required(ErrorMessage ="Vui long nhap mo ta")]
        [StringLength(500)]
        public string? mota { get; set; }
        [Range(0, 10000, ErrorMessage ="gia phai >0 va <10000")]
        public decimal gia { get; set; }
        [ForeignKey("Category")]
        public int cid { get; set; }
        public Category? Categries { get; set; }
    }
}
