using System.ComponentModel.DataAnnotations; //DataAnnotations

namespace ApiBiblioteca.Modelos
{
    public class Contacto // Clase que representa la entidad Contacto
    {
        [Key] // Indica que esta propiedad es la clave primaria
        public int Id { get; set; } // Identificador único del contacto

        [Required] // Campo obligatorio
        public DateTime Fecha { get; set; } // Fecha en la que se registró el contacto

        [Required]
        [StringLength(25)] // Máximo 25 caracteres
        public string Medio { get; set; } // Medio por el cual se realizó el contacto (teléfono, email, etc.)

        [StringLength(250)] // Máximo 250 caracteres
        public string Descripcion { get; set; } // Descripción o notas del contacto

        public int ProspectoId { get; set; } // Clave foránea que enlaza con la entidad Prospecto

        // Propiedad de navegación, referencia
        public Prospecto Prospecto { get; set; } // Permite acceder a los datos del Prospecto relacionado
    }

}
