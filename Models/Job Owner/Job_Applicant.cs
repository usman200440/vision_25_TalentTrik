using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vision_2025__GigHire_.Models.auth;

namespace Vision_2025__GigHire_.Models.Job_Owner
{
    public class Job_Applicant
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [ForeignKey("Job_Posting")]
        public int JobPosting_Id { get; set; }

        [ForeignKey("user")]
        public int Candidate_Id { get; set; }

        public DateTime Applied_On { get; set; } = DateTime.Now;

        [Required]
        public string ResumePath { get; set; }

        public string? Portfolio_Link { get; set; }
        public string? Linkedin_Link { get; set; }

        public string Shortlist { get; set; } = "pending";

        public Register user { get; set; }
        public Job_Posting Job_Posting { get; set; }
    }
}
