using System.ComponentModel.DataAnnotations;

namespace cv.Models.ViewModels
{
    public class UploadPictureViewModel
    {
        [Required(ErrorMessage ="Du måste välja en bild för att kunna ladda upp den till profil")]
        public IFormFile Picture { get; set; }
    }
}
