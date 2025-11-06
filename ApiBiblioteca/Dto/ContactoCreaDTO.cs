using System.ComponentModel.DataAnnotations;

namespace ApiBiblioteca.Dto
{
    public class ContactoCreaDTO // Clase DTO usada para crear un nuevo contacto
    {
        [Required] // Indica que este campo es obligatorio (no puede ser nulo)
        public DateTime Fecha { get; set; } // Fecha en la que se realizó el contacto

        [Required] // Campo obligatorio
        [StringLength(25)] // Longitud máxima de 25 caracteres
        public string Medio { get; set; } // Medio por el que se hizo el contacto (teléfono, email, etc.)

        [StringLength(250)] // Longitud máxima de 250 caracteres
        public string Descripcion { get; set; } // Descripción o detalle adicional del contacto
    }

}
