using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ontap2.Models
{
    public class Product
    {
        [Key]
        public int pid { get; set; }
        [Required(ErrorMessage ="Vui long nhap ten")]
        [StringLength(100)]
        public string? pname { get; set; }
        [Required(ErrorMessage ="Nhap mo ta")]
        [StringLength(300)]
        public string? mota { get; set; }
        [ForeignKey("Category")]
        public int cid { get; set; }
        public Category? Category { get; set; }

    }
}
