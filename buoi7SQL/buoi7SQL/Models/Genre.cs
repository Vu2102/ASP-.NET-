using System.ComponentModel.DataAnnotations;

namespace buoi7SQL.Models
{
    public class Genre
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public ICollection<Moview>? Moviews { get; set; }
    }
}
