using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vision_2025__GigHire_.Models.auth;

namespace Vision_2025__GigHire_.Models.Freelance_Owner
{
    public class Payment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        public string Account_Id { get; set; }

        [ForeignKey("user")]
        public int user_id { get; set; }

        public Register user { get; set; }
    }
}
