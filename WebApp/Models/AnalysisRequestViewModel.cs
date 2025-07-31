using System.ComponentModel.DataAnnotations;

namespace WebApp.Models
{
    public class AnalysisRequestViewModel
    {
        [Required]
        public String Code { get; set; } // Ex: Code d'analyse unique, peut être généré automatiquement
        [Key]
        public int Id { get; set; }

        [Required]
        public int PatientId { get; set; }

        [Required]
        public int DoctorId { get; set; }

        public string? Description { get; set; } = String.Empty;  // Ex: type d’analyse demandée

        public DateTime RequestDate { get; set; } = DateTime.Now;

        public int Status { get; set; } // Ex: En attente, Validé, Refusé
    }
}
