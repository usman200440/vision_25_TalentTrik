using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vision_2025__GigHire_.Models.Freelance_Owner
{
    public class Orderitem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Rar_Url { get; set; }
        public string mp4_Url { get; set; }

        [ForeignKey("Order")]
        public int order_id { get; set; }
        public Order Order { get; set; }

    }
}
