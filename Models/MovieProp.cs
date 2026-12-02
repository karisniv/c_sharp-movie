using System.ComponentModel.DataAnnotations;
namespace MovieWebAPI.Models
{
    public class MovieProp
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(200)]
        public string Description { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Type { get; set; } = string.Empty;


        public int Rating { get; set; }

        //public string? Language { get; set; } = string.Empty;

    }
}
    
    

