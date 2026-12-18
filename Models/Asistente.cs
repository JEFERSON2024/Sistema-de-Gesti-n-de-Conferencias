using System.ComponentModel.DataAnnotations;

namespace GestionConferencias.Models;

public class Asistente
{
    [Key] public int AsistenteId { get; set; }
    [Required, StringLength(80)] public string Nombre { get; set; } = "";
    [Required, StringLength(80)] public string Apellido { get; set; } = "";
    [Required, EmailAddress, StringLength(150)] public string Email { get; set; } = "";
    [Phone, StringLength(25)] public string? Telefono { get; set; }
    public ICollection<Inscripcion> Inscripciones { get; set; } = new List<Inscripcion>();
}
