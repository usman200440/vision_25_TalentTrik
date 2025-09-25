using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vision_2025__GigHire_.Models.Client;
using Vision_2025__GigHire_.Models.Freelance_Owner;
using Vision_2025__GigHire_.Models.Job_Owner;

namespace Vision_2025__GigHire_.Models.auth
{
    public class Register
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "username is required")]
        public string username { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string email {  get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
        public string password { get; set; }
        public string profile_image { get; set; }

        public string? resume { get; set; }

        [ForeignKey("roles")]
        public int role_id { get; set; }

        public Roles roles { get; set; }
        public ICollection<Job_Applicant> jobs { get; set; }

        public Job_Profile profile { get; set; }

        public string status { get; set; } = "active";

        public ICollection<Reports> reports { get; set; }

        public ICollection<Prefields> Prefields { get; set; }
        public ICollection<Save_Jobs> save_Jobs { get; set; }
        public Payment payment { get; set; }
    }
}
