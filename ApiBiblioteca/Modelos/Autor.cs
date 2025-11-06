using System.ComponentModel.DataAnnotations; //DataAnnotations

namespace ApiBiblioteca.Modelos
{
    public class Autor
    {
        //agregar campos, decalrar nombres de los campos
        public int Id { get; set; } //Id siempre es autoincrementable
        [Required]
        public string Nombre { get; set; } = string.Empty;
        //relacionar con la otra tabla
        public List<Libro>? Libros { get; set; } //relacion de uno a muchos
    }
}
