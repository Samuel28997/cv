using System.ComponentModel.DataAnnotations;

namespace cv.Models
{
	public class Project
	{
		public Project()
		{
			UserProjects = new List<UserProject>();
		}

		[Key]
		public int ProjectId { get; set; }

		[Required(ErrorMessage ="Vänligen ange en titel på projektet")]
		[MaxLength(200, ErrorMessage ="Titeln får inte vara längre än 200 karaktärer")]
		[RegularExpression("^[a-zA-ZåäöÅÄÖ0-9 _-]+$",
			ErrorMessage ="Titeln får innehålla bokstäverna A-Ö, siffrorna 0-9, bindesstreck och understreck")]
		public string Title { get; set; }

        [Required(ErrorMessage = "Beskrivning får inte vara tom")]
        [MaxLength(1000, ErrorMessage ="Beskrivningen får inte vara längre än 1000 karaktärer")]
        public string Description { get; set; }

		public int CreatorId { get; set; }

		public virtual User? Creator { get; set; }

        public virtual ICollection<UserProject> UserProjects { get; set; }

    }
}
