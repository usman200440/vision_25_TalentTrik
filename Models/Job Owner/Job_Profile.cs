using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vision_2025__GigHire_.Models.auth;

namespace Vision_2025__GigHire_.Models.Job_Owner
{
    public class Job_Profile
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }

        [Required]
        public string FieldName { get; set; }

        [Required]
        public string CompanyName { get; set; }

        [Required]
        public string Address { get; set; }

        [Required]
        public string Contact { get; set; }


        [EmailAddress]
        public string? Email { get; set; }

        [Url(ErrorMessage = "Please enter a valid URL.")]
        public string? Website_Link { get; set; }

        [Required]
        public string CompanyLogo { get; set; }

        public string status { get; set; } = "active";

        [ForeignKey("user")]
        public int User_Id { get; set; }

        public Register user { get; set; }
    }
}
