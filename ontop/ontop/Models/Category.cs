using System.ComponentModel.DataAnnotations;

namespace ontop.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        [Required(ErrorMessage = "Vui long nhap ten danh muc")]
        [StringLength(200)]
        public string? CategoryName { get; set; }
        [Required(ErrorMessage = "Vui long nhap mo ta danh muc")]
        [StringLength(500)]
        public string? CategoryDescription { get; set; }
        public ICollection<Product>? Products { get; set; }
    }
}
