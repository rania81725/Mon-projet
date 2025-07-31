namespace WebApp.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Specialty { get; set; }
        public virtual ICollection<AnalysisRequest> AnalysisRequests { get; set; } = new List<AnalysisRequest>();
    }
}
