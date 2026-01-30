using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManager.Domain.Entities;

namespace TaskManager.Infrastructure.Persistence.Configurations;

//Tabla tarea
public class TareaConfiguration : IEntityTypeConfiguration<Tarea>
{
    public void Configure(EntityTypeBuilder<Tarea>builder)
    {
        builder.ToTable("Tareas");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Titulo).IsRequired().HasMaxLength(100);
        builder.Property(t => t.FechaCreacion).IsRequired();
        builder.Property(t => t.FechaVencimiento).IsRequired();
        builder.HasOne(t => t.Usuario).WithMany(u => u.Tareas).HasForeignKey(t => t.UsuarioId).OnDelete(DeleteBehavior.Restrict);//evita borrar usuario si tiene tareas
    }
}