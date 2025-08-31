using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyApp.Models
{
    public class Member
    {
        [Key]
        public int MemberId { get; set; }


        [ForeignKey("ParivarId")]

        public int ParivarId { get; set; }

        [Required]
        public string? HindiName { get; set; }

        [Required]
        public string? EnglishName { get; set; }

        [Required]
        public string? RelationType { get; set; } // पुत्र, पुत्री, पत्नी

        public string? RelatedPersonName { get; set; } // नाम of parent/spouse

        [Required]
        [DataType(DataType.Date)]
        public DateOnly? DateOfBirth { get; set; }

        [Required]
        public string? Gender { get; set; }

        public string? LiteracyStatus { get; set; }

        public string? Occupation { get; set; }

        public required string IsHead { get; set; }

        public string? CasteCategory { get; set; }

        public string? RegistrationBasis { get; set; } // जन्म / विवाह

        public string? RegistrationReference { get; set; } // reference no

        public byte[]? SupportDocumentPath { get; set; } // file path

        public string? Remarks { get; set; }

        public string? Mobile { get; set; }

        public string? Aadhaar { get; set; }

        public string? RationCard { get; set; }

        public string? Nrega { get; set; }

        [Required]
        public string? Religion { get; set; }
    }
}
