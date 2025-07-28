using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp.Models
{
    public class AnalysisRequest
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int PatientId { get; set; }
        [ForeignKey("PatientId")]
        public Patient Patient { get; set; }

        [Required]
        public int DoctorId { get; set; }
        [ForeignKey("DoctorId")]
        public Doctor Doctor { get; set; }

        [Required]
        public string Description { get; set; }  // Ex: type d’analyse demandée

        public DateTime RequestDate { get; set; } = DateTime.Now;

        public string Status { get; set; } = "En attente"; // Ex: En attente, Validé, Refusé
    }
}
