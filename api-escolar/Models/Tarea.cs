using System;
using System.Collections.Generic;

namespace api_escolar.Models;

public partial class Tarea
{
    public int Id { get; set; }

    public int MateriaId { get; set; }

    public string Titulo { get; set; } = null!;

    public string? Descripcion { get; set; }

    public DateTime FechaEntrega { get; set; }

    public byte Estado { get; set; }

    public byte Prioridad { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual Materia Materia { get; set; } = null!;
}
