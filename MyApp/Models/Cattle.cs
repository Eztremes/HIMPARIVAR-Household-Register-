using System.ComponentModel.DataAnnotations;

namespace MyApp.Models
{
    public class Cattle
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "परिवार संख्या आवश्यक है।")]
        public int ParivarId { get; set; }

        [Required(ErrorMessage = "पशु चुने।")]
        public string AnimalTypeId { get; set; }  // could be better as enum, but string works for now

        [Required(ErrorMessage = "पशु की नसल आवश्यक है।")]
        public string Naam { get; set; }  // Breed/Type name

        [Required(ErrorMessage = "लिंग आवश्यक है।")]
        public string Gender { get; set; }

        [Required(ErrorMessage = "आयु आवश्यक है।")]
        [Range(0, 100, ErrorMessage = "आयु 0 से 100 के बीच होनी चाहिए।")]
        public int Age { get; set; }

        [Required(ErrorMessage = "रंग आवश्यक है।")]
        public string Color { get; set; }

        [Required(ErrorMessage = "पहचान निशान आवश्यक है।")]
        public string IdentificationMark { get; set; }

        [Required(ErrorMessage = "पंजीकरण नंबर आवश्यक है।")]
        public string RegistrationNumber { get; set; }

        [Required(ErrorMessage = "मोबाइल नंबर आवश्यक है।")]
        [Phone(ErrorMessage = "सही मोबाइल नंबर दर्ज करें।")]
        public string MobileNumber { get; set; }

        [Required(ErrorMessage = "घर का पता आवश्यक है।")]
        public string Address { get; set; }

        public string? Remarks { get; set; }
    }
}
