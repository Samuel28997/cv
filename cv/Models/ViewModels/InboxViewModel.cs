namespace cv.Models;

public class InboxViewModel
{
    public IEnumerable<Message> Messages { get; set; }
    public Message SelectedMessage { get; set; }
}
