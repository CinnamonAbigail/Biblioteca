namespace ApiBiblioteca.Dto
{
    public class ContactoDTO
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Medio { get; set; }
        public string Descripcion { get; set; }
    }

}

//permite adicionar los datos, no necesita id porque es autoincremental
