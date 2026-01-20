
namespace cv.Models
{
    public class UserProject
    {
        public int UserId { get; set; }
        public int ProjectId { get; set; }

        // Navigations properties
        public virtual User User { get; set; }
        public virtual Project Project { get; set; }
    }
}
