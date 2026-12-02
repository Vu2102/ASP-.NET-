using System.ComponentModel.DataAnnotations;

namespace ontap3.Models
{
    public class Category
    {
        [Key]
        public int cid { get; set; }
        public string? cname { get; set; }
        public ICollection<Product>? Products { get; set; }
    }
}
