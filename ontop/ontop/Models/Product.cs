using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ontop.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }
        [Required(ErrorMessage ="Vui long nhap ten san pham")]
        [StringLength(200)]
        public string? ProductName { get; set; }
        [Required(ErrorMessage ="Vui long nhap mo ta")]
        [StringLength(500)]
        public string? ProductDescription { get; set; }
        [Required(ErrorMessage = "Vui long nhap gia san pham")]
        [Range(0,10000, ErrorMessage = "Gia phai nam trong khoang 0-10000")]
        public decimal ProductPrice { get; set; }
        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
