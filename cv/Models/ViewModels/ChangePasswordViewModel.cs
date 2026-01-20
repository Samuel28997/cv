namespace cv.Models
{
    using System.ComponentModel.DataAnnotations;

    public class ChangePasswordViewModel
    {
        [Required(ErrorMessage = "E-post är obligatoriskt.")]
        [EmailAddress(ErrorMessage = "Ogiltig e-postadress.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Lösenord är obligatoriskt.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Nytt lösenord är obligatoriskt.")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Det nya lösenordet måste vara minst 6 tecken långt.")]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "Bekräfta nytt lösenord är obligatoriskt.")]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Det nya lösenordet och bekräftelsen stämmer inte överens.")]
        public string NewPasswordRepeat { get; set; }
    }

}
