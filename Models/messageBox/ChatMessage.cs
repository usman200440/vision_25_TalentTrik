using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vision_2025__GigHire_.Models.messageBox
{
    public class ChatMessage
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int SenderId { get; set; }
        public int ReceiverId { get; set; }

        [Required]
        public string MessageText { get; set; }
        public DateTime SentAt { get; set; } = DateTime.Now;

        public string seen { get; set; } = "unseen";

    }

}
