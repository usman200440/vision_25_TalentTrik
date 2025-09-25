using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Vision_2025__GigHire_.Models.Freelance_Owner
{
    public class Faq
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Questing { get; set; }
        public string Answer { get; set; }

        [ForeignKey("Gig")]
        public int GigId { get; set; }
        public Gig Gig { get; set; }
    }
}
