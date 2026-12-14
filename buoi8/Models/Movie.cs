using System.ComponentModel.DataAnnotations;

namespace buoi8.Models
{
    public class Movie
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; } = string.Empty;
        [DataType(DataType.Date)]
        public DateTime ReleaseDate { get; set; }
        public int GenreId { get; set; }
        //Navigation property
        public Genre? Genre { get; set; }

    }
}
