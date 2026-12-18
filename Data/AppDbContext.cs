using GestionConferencias.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionConferencias.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Conferencia> Conferencias => Set<Conferencia>();
    public DbSet<Asistente> Asistentes => Set<Asistente>();
    public DbSet<Inscripcion> Inscripciones => Set<Inscripcion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Conferencia>(entity =>
        {
            entity.ToTable("Conferencias");
            entity.Property(e => e.ConferenciaId).HasColumnName("conferencia_id");
            entity.Property(e => e.Nombre).HasColumnName("nombre");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.Ubicacion).HasColumnName("ubicacion");
            entity.Property(e => e.Descripcion).HasColumnName("descripcion");
        });
        modelBuilder.Entity<Asistente>(entity =>
        {
            entity.ToTable("Asistentes");
            entity.Property(e => e.AsistenteId).HasColumnName("asistente_id");
            entity.Property(e => e.Nombre).HasColumnName("nombre");
            entity.Property(e => e.Apellido).HasColumnName("apellido");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.Telefono).HasColumnName("telefono");
            entity.HasIndex(e => e.Email).IsUnique();
        });
        modelBuilder.Entity<Inscripcion>(entity =>
        {
            entity.ToTable("Inscripciones");
            entity.Property(e => e.InscripcionId).HasColumnName("inscripcion_id");
            entity.Property(e => e.ConferenciaId).HasColumnName("conferencia_id");
            entity.Property(e => e.AsistenteId).HasColumnName("asistente_id");
            entity.Property(e => e.FechaRegistro).HasColumnName("fecha_registro");
            entity.HasIndex(e => new { e.ConferenciaId, e.AsistenteId }).IsUnique();
        });
        modelBuilder.Entity<Inscripcion>().HasOne(i => i.Conferencia).WithMany(c => c.Inscripciones).HasForeignKey(i => i.ConferenciaId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Inscripcion>().HasOne(i => i.Asistente).WithMany(a => a.Inscripciones).HasForeignKey(i => i.AsistenteId).OnDelete(DeleteBehavior.Cascade);
    }
}
