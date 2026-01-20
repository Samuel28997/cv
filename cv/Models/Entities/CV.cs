using System.ComponentModel.DataAnnotations;

namespace cv.Models
{
	public class CV
	{
		[Key]
		public int CVId { get; set; }

        [Required(ErrorMessage = "Sammanfattningsfältet är obligatoriskt.")]
        public string Summary { get; set; }

        [Required(ErrorMessage = "Kompetensfältet är obligatoriskt.")]
        public string Skills { get; set; }

        [Required(ErrorMessage = "Erfarenhetsfältet är obligatoriskt.")]
        public string Experience { get; set; }

        [Required(ErrorMessage = "Utbildningsfältet är obligatoriskt.")]
        public string Education { get; set; }

		public byte[]? CVPicture { get; set; }

        public virtual ICollection<UserVisitsCV> UserVisitsCVs { get; set; } = new List<UserVisitsCV>();
    }
}
