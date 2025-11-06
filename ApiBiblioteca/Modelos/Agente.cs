using System.ComponentModel.DataAnnotations; //DataAnnotations

namespace ApiBiblioteca.Modelos
{
    public class Agente
    {
        [Key]
        public int Id { get; set; } //clave primaria  get:obtener, set:poner

        [Required]
        [StringLength(70, ErrorMessage = "El campo {0} no debe exceder de {1} caracteres.")]
        public string Nombre { get; set; } //Nombre es el nombre de ese campo, cadena de caracteres

        //propiedad de la navegacion: relacion muchos a muchos
        public List<AgenteProspecto> AgentesProspectos { get; set; }

    }
}
