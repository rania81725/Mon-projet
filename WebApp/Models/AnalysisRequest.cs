using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp.Models
{
    public class AnalysisRequest
    {
        public String Code { get; set; } // Ex: Code d'analyse unique, peut être généré automatiquement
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

        public int Status { get; set; } // Ex: En attente, Validé, Refusé
    }
}
