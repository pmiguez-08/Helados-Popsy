using System;
using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Entities;

public class Tarea
{
    public int Id {get; set;}

    public string Titulo {get; set;}= string.Empty;

    public string? Descripcion {get; set;}

    public DateTime FechaCreacion{get; set;}

    public DateTime FechaVencimiento {get; set;}

    //Estado es un enum (Pendiente, EnProgreso, Completada)
    public EstadoTarea Estado {get; set;} = EstadoTarea.Pendiente;
// Usuario conecta la tarea con user
    public int UsuarioId {get; set;}
//Usuario objeto completo
    public Usuario? Usuario {get; set;}
}