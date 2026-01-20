namespace cv.Models
{
    public class UserVisitsCV
    {

        public int UserId { get; set; }
        public int CVId { get; set; }

        // Navigations properties
        public virtual User User { get; set; }
        public virtual CV CV { get; set; }
    }
}
