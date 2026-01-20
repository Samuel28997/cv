using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace cv.Models.Entities
{
    [Serializable]
    public class ProfileExport
    {
        //User export data
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string Address { get; set; }

        //CV export data
        public string? Summary { get; set; }

        public string? Skills { get; set; }

        public string? Experience { get; set; }

        public string? Education { get; set; }

        [XmlArray("Projects")]
        [XmlArrayItem("Project")]
        public List<ProjectExport> Projects { get; set; } = new List<ProjectExport>();
    }
    public class ProjectExport
    {
        public string Title { get; set; }
        public string? Description { get; set; }
    }
}
