using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace KiemTra1.Models
{
    public class Category
    {
        [Key]
        public int cid { get; set; }
        [Required(ErrorMessage ="Vui long nhap ten")]
        [StringLength(100)]
        public string? cname { get; set; }
        [Required(ErrorMessage ="Vui long nhap mo ta")]
        [StringLength(300)]
        public string? mota { get; set; }
        public ICollection<Product>? Products { get; set; }
    }
}
