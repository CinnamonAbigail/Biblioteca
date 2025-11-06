using System.ComponentModel.DataAnnotations;

namespace ApiBiblioteca.Dto
{
  
    public class AgenteCreaDTO
    {
        [Required]
        //indica que el campo es obligatorio

        [StringLength(70, ErrorMessage = "El campo {0} no debe exceder de {1} caracteres.")]
        //limita la longitud máxima del texto a 70 caracteres y define un mensaje de error personalizado

        public string Nombre { get; set; }
        //campo público de tipo string llamada "Nombre"
    }

}
