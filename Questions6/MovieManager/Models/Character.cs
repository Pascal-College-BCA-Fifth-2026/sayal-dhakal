using System.ComponentModel.DataAnnotations;

namespace MovieManager.Models
{
    public class Character
    {
        public int MovieId { get; set; }

        public Movie? Movie { get; set; }

        public int ActorId { get; set; }

        public Actor? Actor { get; set; }

        [Required]
        public string CharacterName { get; set; } = "";

        public decimal Pay { get; set; }

        public int ScreenTime { get; set; }
    }
}