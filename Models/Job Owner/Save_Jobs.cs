using System.ComponentModel.DataAnnotations.Schema;
using Vision_2025__GigHire_.Models.auth;

namespace Vision_2025__GigHire_.Models.Job_Owner
{
    public class Save_Jobs
    {
        public int Id { get; set; }

        [ForeignKey("user")]
        public int userid { get; set; }

        [ForeignKey("job")]
        public int job_id { get; set; }

        public Job_Posting job { get; set; }
        public Register user { get; set; }
    }
}
