using System.ComponentModel.DataAnnotations;

namespace KiemTra1.Models
{
    public class ViewProduct
    {
        [Key]
        public int pid { get; set; }
        public string? pname { get; set; }
        public decimal gia { get; set; }
        public string? mota { get; set; }
        public string? cname { get; set; }
    }
}
