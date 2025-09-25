using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vision_2025__GigHire_.Models.Client
{
    public class ResumeTemplate
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public string template_id { get; set; }

        [Required]
        public string template_images { get; set; }

        public string status { get; set; } = "active";
    }
}
