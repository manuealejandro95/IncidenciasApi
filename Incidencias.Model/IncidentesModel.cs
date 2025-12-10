using System.ComponentModel.DataAnnotations;

namespace Incidencias.Model
{
    public enum IncidentStatus
    {
        Open = 0,
        InProgress = 1,
        Closed = 2
    }
    public class IncidentesModel
    {
        [Key]
        public Guid Id { get; set; } // UUID para evitar colisiones en alta concurrencia

        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        public IncidentStatus Status { get; set; }

        // Relaciones (Simplificadas con IDs para el ejemplo)
        [Required]
        public int UserId { get; set; }

        [Required]
        public int CategoryId { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

    }

    // --- DTOs con Validaciones Básicas ---
    public class CreateIncidentDto
    {
        [Required(ErrorMessage = "Campo título es obligatorio.")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "El título debe tener entre 5 y 100 caracteres.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Campo descripción es obligatorio.")]
        public string Description { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Debes especificar una categoría válida.")]
        public int CategoryId { get; set; }
    }

    public class UpdateIncidentDto
    {
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [EnumDataType(typeof(IncidentStatus), ErrorMessage = "El estado agregado, no existe en el sistema.")]
        public IncidentStatus Status { get; set; }
    }
}
