using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Vision_2025__GigHire_.Models.Freelance_Owner
{
    public class GigImage
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ImageId { get; set; }
        [Required]
        public string ImageUrl { get; set; }
        [ForeignKey("Gig")]
        public int GigId { get; set; }
        public Gig Gig { get; set; }
    }
}
