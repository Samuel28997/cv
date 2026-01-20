using System.ComponentModel.DataAnnotations;

namespace cv.Models;
public class RegisterViewModel : User
{
    [Required(ErrorMessage = "Förnamn är obligatoriskt.")]
    [StringLength(50, ErrorMessage = "Förnamnet kan inte vara längre än 50 tecken.")]
    public string FirstName { get; set; }

    [Required(ErrorMessage = "Efternamn är obligatoriskt.")]
    [StringLength(50, ErrorMessage = "Efternamnet kan inte vara längre än 50 tecken.")]
    public virtual string LastName { get; set; }

    [Required(ErrorMessage = "Adress är obligatorisk.")]
    [StringLength(100, ErrorMessage = "Adressen kan inte vara längre än 100 tecken.")]
    public virtual string Address { get; set; }

    [Required(ErrorMessage = "E-postadress är obligatorisk.")]
    [EmailAddress(ErrorMessage = "Ange en giltig e-postadress.")]
    public virtual string Email { get; set; }

    [Required(ErrorMessage = "Lösenord är obligatoriskt.")]
    [StringLength(100, ErrorMessage = "Lösenordet måste vara minst 6 tecken långt.", MinimumLength = 6)]
    [DataType(DataType.Password)]
    public virtual string Password { get; set; }

    [Required(ErrorMessage = "Vänligen upprepa lösenordet.")]
    [Compare(nameof(Password), ErrorMessage = "Lösenorden matchar inte.")]
    [DataType(DataType.Password)]
    public string RepeatedPassword { get; set; }
}
