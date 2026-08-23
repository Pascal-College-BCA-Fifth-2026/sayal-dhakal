using System.ComponentModel.DataAnnotations;

namespace MovieManager.Models
{
    public class Actor
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = "";

        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; }

        public string BirthCity { get; set; } = "";

        public string BirthCountry { get; set; } = "";

        public int Height { get; set; }

        public string Biography { get; set; } = "";

        public string Gender { get; set; } = "";

        public decimal NetWorth { get; set; }

        public List<Character> Characters { get; set; } = new();
    }
}