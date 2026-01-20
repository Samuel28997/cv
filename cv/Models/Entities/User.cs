using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace cv.Models
{
    public class User : IdentityUser<int>
    {
        [Required(ErrorMessage = "Ange ditt förnamn")]
        [MaxLength(50)]
        public string FirstName { get; set; }

        [Required(ErrorMessage ="Ange ditt efternamn")]
        [MaxLength(50)]
        public string LastName { get; set; }

        public string Address { get; set; }

        [Required(ErrorMessage = "Email är obligatorisk")]
        [EmailAddress(ErrorMessage = "Vänligen ange en giltig epostadress")]
        public override string Email { get; set; }

        public string? Password { get; set; }

        public byte[]? ProfilePicture { get; set; }

        public bool IsPrivate { get; set; } = false;

        public bool Deactivated { get; set; } = false;

        public int? CVId { get; set; }  // FK till CV tabell

        [ForeignKey("CVId")]
        public virtual CV? CV { get; set; } // Navigations property

        public virtual ICollection<UserProject> UserProjects { get; set; } = new List<UserProject>();

        public virtual ICollection<UserVisitsCV> UserVisitsCVs { get; set; } = new List<UserVisitsCV>();


    }
}
