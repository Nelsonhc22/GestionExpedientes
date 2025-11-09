using System.ComponentModel.DataAnnotations;

namespace GestionExpedientes.Models
{
    public class Expediente
    {
        public int ExpedienteId { get; set; }
        public int AlumnoId { get; set; }
        public int MateriaId { get; set; }
        public decimal NotaFinal { get; set; }
        public string Observaciones { get; set; } = "";
        public string NombreAlumno { get; set; } = "";
        public string NombreMateria { get; set; } = "";
    }
}