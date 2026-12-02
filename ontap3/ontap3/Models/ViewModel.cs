using System.ComponentModel.DataAnnotations;

namespace ontap3.Models
{
    public class ViewModel
    {
        [Key]
        public int pid { get; set; }
        public string? pname { get; set; }
        public string? mota { get; set; }
        public int cid { get; set; }

    }
}
