namespace api_escolar.DTOs.Materia
{
    public class MateriaRespuestaDto
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string? Profesor { get; set; }

        public string? Color { get; set; }

        public int CantidadTareas { get; set; }
    }
}
