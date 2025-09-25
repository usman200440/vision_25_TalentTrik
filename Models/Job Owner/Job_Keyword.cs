using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vision_2025__GigHire_.Models.Job_Owner
{
    public class Job_Keyword
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public string Keyword { get; set; }

        [ForeignKey("job")]
        public int job_id { get; set; }
        public Job_Posting job { get; set; }
    }
}
