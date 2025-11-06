using System.ComponentModel.DataAnnotations; //DataAnnotations

namespace ApiBiblioteca.Modelos
{
    public class Prospecto
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(70, ErrorMessage = "El campo {0} no debe exceder de {1} caracteres")]
        public string Nombre { get; set; }   
        public string UrlPerfil { get; set; }

        //propiedades de navegacion: relacion 1:n
        public List<Contacto> Contactos { get; set; }

        //propiedad de la navegacion: relacion muchos a muchos
        public List<AgenteProspecto> AgentesProspectos { get; set; }
    }
}
