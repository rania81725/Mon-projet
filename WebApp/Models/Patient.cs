using System.ComponentModel.DataAnnotations;

namespace WebApp.Models
{
    public class Patient
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; }
        public virtual ICollection<AnalysisRequest> AnalysisRequests { get; set; } = new List<AnalysisRequest>();

    }
}
