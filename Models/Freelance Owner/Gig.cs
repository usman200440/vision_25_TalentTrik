using DocumentFormat.OpenXml.Spreadsheet;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Vision_2025__GigHire_.Models.auth;

namespace Vision_2025__GigHire_.Models.Freelance_Owner
{
    public class Gig
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GigId { get; set; }
        [Required]
        [MinLength(5, ErrorMessage = "Gig title must be at least 5 characters long.")]
        public string Title { get; set; }
        [Required]
        [MinLength(20, ErrorMessage = "Description must be at least 20 characters long.")]
        public string Description { get; set; }
        public string Category { get; set; }
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        [ForeignKey("User")]
        public int SellerId { get; set; }
        public string blocked { get; set; }
        public Register User { get; set; }
        public ICollection<GigPackage> Packages { get; set; }
        public ICollection<GigImage> GigImages { get; set; }
        public ICollection<Faq> faqs { get; set; }
        public ICollection<Order> Orders { get; set; }
    }
}
