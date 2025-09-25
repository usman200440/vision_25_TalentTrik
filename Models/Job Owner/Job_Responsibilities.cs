using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Vision_2025__GigHire_.Models.Job_Owner
{
    public class Job_Responsibilities
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public string responisbilites { get; set; }

        [ForeignKey("job")]
        public int job_id { get; set; }
        public Job_Posting job { get; set; }
    }
}
