using System.ComponentModel.DataAnnotations;

namespace Vision_2025__GigHire_.Models.auth
{
    public class Login
    {
        [Required]
        public string email { get; set; }
        [Required]
        public string password { get; set; }
    }
}
