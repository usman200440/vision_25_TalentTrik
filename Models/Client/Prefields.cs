using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vision_2025__GigHire_.Models.auth;

namespace Vision_2025__GigHire_.Models.Client
{
    public class Prefields
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Name { get; set; }

        [ForeignKey("user")]
        public int Userid { get; set; }
        public Register user { get; set; }
    }
}
