using System;
using System.Collections.Generic;

namespace api_escolar.Models;

public partial class Materia
{
    public int Id { get; set; }

    public int UsuarioId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Profesor { get; set; }

    public string? Color { get; set; }

    public virtual ICollection<Tarea> Tareas { get; set; } = new List<Tarea>();

    public virtual Usuario Usuario { get; set; } = null!;
}
