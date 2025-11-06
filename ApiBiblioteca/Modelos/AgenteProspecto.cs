using System.ComponentModel.DataAnnotations; //DataAnnotations

namespace ApiBiblioteca.Modelos
{
    public class AgenteProspecto
    {
        //llaves foraneas
        // Propiedad de clave foránea que enlaza con la entidad 'Agente'
        public int AgenteId { get; set; }
        // Propiedad de clave foránea que enlaza con la entidad 'Prospecto'
        public int ProspectoId { get; set; }
        public int Orden { get; set; }
        public DateTime FechaAsignacion { get; set; }

        //alucion a las tablas
        // Propiedad de navegación que permite acceder a los datos
        // completos del Agente relacionado
        public Agente Agente { get; set; }
        // Propiedad de navegación que permite acceder a los datos
        // completos del Prospecto relacionado
        public Prospecto Prospecto { get; set; }
    }
}
