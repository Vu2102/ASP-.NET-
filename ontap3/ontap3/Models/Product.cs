using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ontap3.Models
{
    public class Product
    {
        [Key]
        public int pid { get; set; }
        public string? cname { get; set; }
        public string? mota { get; set; }
        [ForeignKey("Category")]
        public int cid { get; set; }
        public Category? Category { get; set; }


    }
}
