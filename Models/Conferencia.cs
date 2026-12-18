using System.ComponentModel.DataAnnotations;

namespace GestionConferencias.Models;

public class Conferencia
{
    [Key] public int ConferenciaId { get; set; }
    [Required, StringLength(120)] public string Nombre { get; set; } = "";
    [Required, DataType(DataType.Date)] public DateTime Fecha { get; set; } = DateTime.Today;
    [Required, StringLength(160)] public string Ubicacion { get; set; } = "";
    [StringLength(1000)] public string? Descripcion { get; set; }
    public ICollection<Inscripcion> Inscripciones { get; set; } = new List<Inscripcion>();
}
