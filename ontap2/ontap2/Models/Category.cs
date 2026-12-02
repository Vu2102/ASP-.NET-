using System.ComponentModel.DataAnnotations;
using System.Net.Http.Headers;

namespace ontap2.Models
{
    public class Category
    {
        [Key]
        public int cid { get; set; }
        [Required(ErrorMessage ="Vui long nhap ten")]
        [StringLength(200)]
        public string? cname { get; set; }
        public ICollection<Product>? Products { get; set; }
    }
}
