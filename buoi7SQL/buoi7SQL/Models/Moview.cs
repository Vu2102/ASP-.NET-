using System.ComponentModel.DataAnnotations;

namespace buoi7SQL.Models
{
    public class Moview
    {
        public int Id { get; set; }
        [Required]
        public string? Title { get; set; }
        [DataType(DataType.Date)]
        public DateTime ReleaseDate { get; set; }
        public int GenreId { get; set; }
        public Genre? Genre { get; set; }
    }
}
