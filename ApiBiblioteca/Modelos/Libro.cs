using System.ComponentModel.DataAnnotations; //DataAnnotations


namespace ApiBiblioteca.Modelos
{
    public class Libro
    {
        //campos, decalrar nombres de los campos
        public int Id { get; set; }
        [Required] //en mysql seria notnull
        
        public string Titulo { get; set; }
        [Required]
        public int AutorId { get; set; }//llave foranea
        public Autor Autor { get; set; } //refernecia de la tabla de donde est la llave foranea 

    }
}
