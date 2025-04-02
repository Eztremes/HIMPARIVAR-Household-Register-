using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace MyApp.Models
{
    public class Relation
    {
        [Key] // Primary Key
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Auto-Increment ID
        public int Id { get; set; }

        [Required] // Ensure Name is not null
        [Column(TypeName = "NVARCHAR(100)")]
        public string Name { get; set; }  // Hindi Name

        [Required]
        [Column(TypeName = "NVARCHAR(100)")]
        public string EnglishName { get; set; } // English Name
    }
}
