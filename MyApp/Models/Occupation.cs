namespace MyApp.Models
{
    using System.ComponentModel.DataAnnotations;

    public class Occupation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [MaxLength(100)]
        public string EnglishName { get; set; }
    }
}
