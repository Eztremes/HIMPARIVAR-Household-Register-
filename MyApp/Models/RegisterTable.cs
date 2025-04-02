using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.RegularExpressions;

namespace MyApp.Models
{
    public class RegisterTable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)] // Prevents auto-increment
        public int Id { get; set; }

        public RegisterTable()
        {
            Id = GenerateUniqueId(); // Generates a unique 8-digit ID
        }

        private static int GenerateUniqueId()
        {
            Random random = new Random();
            return random.Next(10000000, 99999999); // Generates an 8-digit random number
        }

        [Required(ErrorMessage = "गाँव चयन करना आवश्यक है।")]
        public string Village { get; set; }


        [Required(ErrorMessage = "मकान न. आवश्यक है।")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "मकान संख्या केवल अक्षर और संख्याएँ होनी चाहिए")]
        public string HouseNumber { get; set; }

        [Required(ErrorMessage = "परिवार की आर्थिक स्थिति चयन करें।")]
        [Display(Name = "परिवार की आर्थिक स्थिति")]
        public string EconomicsStatus { get; set; }

        [Display(Name = "BPL संख्या")]
        [RegularExpression(@"^\d+$", ErrorMessage = "BPL संख्या केवल अंक होनी चाहिए।")]
        public string? BPLNumber { get; set; }

        [Display(Name = "बीपीएल समीक्षा वर्ष।")]
        public DateOnly? BPLSameekshaYear { get; set; }

        [Required(ErrorMessage = "वर्ग चयन करना आवश्यक है।")]
        public string Category { get; set; }

        public string? SubCategory { get; set; }

        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Ration Card केवल अक्षर और संख्याएँ होनी चाहिए।")]
        public string? RationCardNumber { get; set; }

        [Required(ErrorMessage = "परिवार का मोबाइल नंबर आवश्यक है।")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "मोबाइल नंबर 10 अंकों का होना चाहिए।")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "कृपया 10 अंकों का वैध मोबाइल नंबर दर्ज करें।")]
        public string FamilyMobileNumber { get; set; }

        [Required(ErrorMessage = "सहायक दस्तावेज़ का प्रकार चयन करना आवश्यक है।")]
        public string DocumentType { get; set; }

        [Required(ErrorMessage = "दस्तावेज़ अपलोड करें।")]
        [RegularExpression(@"^.+\.pdf$", ErrorMessage = "केवल PDF फ़ाइल की अनुमति है।")]
        public string DocumentPath { get; set; }

        public string? Address { get; set; }

        // Head of Family Details
        [Required(ErrorMessage = "अंग्रेजी में नाम आवश्यक है।")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "नाम केवल अक्षर होने चाहिए।")]
        public string HeadNameEnglish { get; set; }

        [Required(ErrorMessage = "हिंदी में नाम आवश्यक है।")]
        public string HeadNameHindi { get; set; }

        [Required(ErrorMessage = "नाम आवश्यक है।")]
        public string GuardianRelation { get; set; }

        [Required(ErrorMessage = "माता/पिता/पति का नाम आवश्यक है।")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "नाम केवल अक्षर होने चाहिए।")]
        public string GuardianName { get; set; }

        [Required(ErrorMessage = "सम्बधी के साथ संबध आवश्यक है।")]
        public string Relation { get; set; }

        [Required(ErrorMessage = "जन्म तिथि आवश्यक है।")]
        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage = "परिवार का मोबाइल नंबर आवश्यक है।")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "मोबाइल नंबर 10 अंकों का होना चाहिए।")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "कृपया 10 अंकों का वैध मोबाइल नंबर दर्ज करें।")]
        public string? MobileNumber { get; set; }

        [Required(ErrorMessage = "लिंग चयन करना आवश्यक है।")]
        public string Gender { get; set; }

        [Required(ErrorMessage = "दर्ज करने का आधार आवश्यक है।")]
        public string RegistrationBasis { get; set; }

        public string? RefrenceNumber { get; set; }

        [Required(ErrorMessage = "शैक्षणिक योग्यता आवश्यक है।")]
        public string EducationQualification { get; set; }

        [Required(ErrorMessage = "आजीविका का साधन आवश्यक है।")]
        public string Occupation { get; set; }

        [Required(ErrorMessage = "वर्ग चयन करना आवश्यक है।")]
        public string CasteCategory { get; set; }

        // Additional Fields
        [Required(ErrorMessage = "धर्म आवश्यक है।")]
        public string Religion { get; set; }

        [Required(ErrorMessage = "आधार कार्ड नंबर आवश्यक है।")]
        [StringLength(12, MinimumLength = 12, ErrorMessage = "आधार कार्ड 12 अंकों का होना चाहिए।")]
        [RegularExpression(@"^\d{12}$", ErrorMessage = "कृपया एक मान्य 12-अंकीय आधार कार्ड संख्या दर्ज करें।")]
        public string AadharNumber { get; set; }

        [Required(ErrorMessage = "दस्तावेज़ (Bonafide Himachali) आवश्यक है।")]
        [RegularExpression(@"^.+\.pdf$", ErrorMessage = "केवल PDF फ़ाइल की अनुमति है।")]
        public string BonofideDocumentPath { get; set; }

        public string? Comments { get; set; }
    }
}


/*dotnet ef migrations add GuardianRelationToRegisterTable --project MyApp --startup-project MyApp
dotnet ef database update --project MyApp --startup-project MyApp*/