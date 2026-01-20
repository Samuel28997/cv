using System.ComponentModel.DataAnnotations;

namespace cv.Models;

public class SendMessageViewModel
{
[Required]
public int ReceiverId { get; set; } // The visited user's ID

[Required(ErrorMessage = "Meddelanden får inte var tomma.")]
[StringLength(500, ErrorMessage = "Meddelanden får inte överstiga 500 tecken.")]
public string Content { get; set; }

public int? SenderId { get; set; }

[Required(ErrorMessage = "Avsändare måste anges.")]
public string SenderName { get; set; }

public bool IsUserAuthenticated { get; set; } // Flaggar för readonly i avsändarfältet. }

}
