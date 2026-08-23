using System.ComponentModel.DataAnnotations;

namespace MovieManager.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = "";

        public double Rating { get; set; }

        public decimal Budget { get; set; }

        public decimal Gross { get; set; }

        [Display(Name = "Release Date")]
        public DateTime ReleaseDate { get; set; }

        public string Genre { get; set; } = "";

        public int Runtime { get; set; }

        public string Summary { get; set; } = "";

        public List<Character> Characters { get; set; } = new();
    }
}