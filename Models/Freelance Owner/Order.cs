using DocumentFormat.OpenXml.Spreadsheet;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Vision_2025__GigHire_.Models.auth;

namespace Vision_2025__GigHire_.Models.Freelance_Owner
{
    public class Order
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderId { get; set; }
        [Required]
        public DateTime OrderDate { get; set; } = DateTime.Now;
        [Required]
        public string Status { get; set; } = "Pending";
        [Required]
        public string review { get; set; }
        [Required]
        [Range(5, int.MaxValue)]
        public decimal Amount { get; set; }
        [ForeignKey("User")]
        public int BuyerId { get; set; }
        public Register User { get; set; }
        [ForeignKey("Gig")]
        public int GigId { get; set; }
        public Gig Gig { get; set; }

        public string paid_status { get; set; } = "unpaid";

        public ICollection<Orderitem> orderitems { get; set; }

    }
}
