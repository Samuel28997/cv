using System.ComponentModel.DataAnnotations;

namespace cv.Models
{
    public class ProfileView
    {
        [Key]
        public int ViewId { get; set; }

        public int? ViewerId { get; set; }
        public virtual User Viewer { get; set; }

        public int ViewedUserId { get; set; }
        public virtual User ViewedUser { get; set; }
    }
}
