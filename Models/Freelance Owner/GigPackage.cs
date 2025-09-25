using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Vision_2025__GigHire_.Models.Freelance_Owner
{
    public class GigPackage
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PackageId { get; set; }

        [Required]
        public string PackageName { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Delivery days must be at least 1.")]
        public int DeliveryDays { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Revision must be at least 1.")]
        public int Revision { get; set; }

        [Required]
        [Range(5, int.MaxValue, ErrorMessage = "Price must be at least $5.")]
        public decimal Price { get; set; }
        public string Features { get; set; }

        [ForeignKey("Gig")]
        public int GigId { get; set; }
        public Gig Gig { get; set; }
    }
}
