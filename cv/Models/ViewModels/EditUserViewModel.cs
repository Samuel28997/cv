using System.ComponentModel.DataAnnotations;

namespace cv.Models
{
    public class EditUserViewModel
    {
        [Required(ErrorMessage = "Ange ditt förnamn")]
        [MaxLength(50)]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Ange ditt efternamn")]
        [MaxLength(50)]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Ange Adress")]
        [MaxLength(100)]
        public string Address { get; set; }

        public bool IsPrivate { get; set; } 
    }
}
