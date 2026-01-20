using System.ComponentModel.DataAnnotations;

namespace cv.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage="Vänligen ange en email")]
        [EmailAddress(ErrorMessage = "Vänligen mata in email i rätt format \"xx@yy\"")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Vänligen ange lösenord")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public bool RememberMe { get; set; } 
    }
}
