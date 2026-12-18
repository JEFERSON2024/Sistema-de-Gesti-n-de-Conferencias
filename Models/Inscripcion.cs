using System.ComponentModel.DataAnnotations;

namespace GestionConferencias.Models;

public class Inscripcion
{
    [Key] public int InscripcionId { get; set; }
    [Required] public int ConferenciaId { get; set; }
    [Required] public int AsistenteId { get; set; }
    public DateTime FechaRegistro { get; set; } = DateTime.Now;
    public Conferencia? Conferencia { get; set; }
    public Asistente? Asistente { get; set; }
}
