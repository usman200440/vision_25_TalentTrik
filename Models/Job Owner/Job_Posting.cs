using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vision_2025__GigHire_.Models.Job_Owner
{
    public class Job_Posting
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        [MinLength(20, ErrorMessage = "Description must be at least 20 characters.")]
        [DataType(DataType.MultilineText)]
        [Column(TypeName = "nvarchar(max)")] // Or "text" depending on DB
        public string Description { get; set; }


        public string Main_Location { get; set; }

        [Required]
        public string JobType { get; set; } // Full-Time, Remote, etc.

        [Required]
        [Range(50, double.MaxValue, ErrorMessage = "Salary must be at least 50.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Salary { get; set; }

        [Required]
        public DateTime PostedOn { get; set; } = DateTime.Now;

        
        public string? Contact { get; set; }

        
        public string? Email { get; set; }

        
        public string? Address { get; set; }

        public string Gender { get; set; } = "both";

        [ForeignKey("Profile")]
        public int Company_Id { get; set; }

        [Required]
        public DateTime ApplyingLastDate { get; set; }

        [Required]
        public DateTime JobExpiryDate { get; set; }

        [Required]
        public string Country { get; set; }

        [Required]
        public string City { get; set; }

        public string status { get; set; } = "on";

        public Job_Profile Profile { get; set; }

        public ICollection<Save_Jobs> save_Jobs { get; set; }
        public ICollection<Job_Applicant> Applicants { get; set; }
        public ICollection<Job_Keyword> job_Keywords { get; set; }

        public ICollection<Reports> reports { get; set; }
        public ICollection<Job_Responsibilities> job_Responsibilities { get; set; }
    }
}
