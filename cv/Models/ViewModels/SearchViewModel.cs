using System.ComponentModel.DataAnnotations;

namespace cv.Models.ViewModels
{
    public class SearchViewModel
    {
        [Required(ErrorMessage ="Sökbaren får inte vara tom")]
        public string SearchString { get; set; }
    }
}
