using System.ComponentModel.DataAnnotations;

namespace ontop.Models
{
    public class ViewProduct
    {
        [Key]
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public string? ProductDescription { get; set; }
        public decimal ProductPrice { get; set; }
        public string? CategoryName { get; set; }
    }
}
