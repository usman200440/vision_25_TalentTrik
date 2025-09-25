using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vision_2025__GigHire_.Models.auth;

namespace Vision_2025__GigHire_.Models.Job_Owner
{
    public class Reports
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Name { get; set; }

        [ForeignKey("user")]
        public int user_id { get; set; }

        [ForeignKey("job")]
        public int job_id { get; set; }
        public Register user { get; set; }

        public Job_Posting job { get; set; }
    }
}
