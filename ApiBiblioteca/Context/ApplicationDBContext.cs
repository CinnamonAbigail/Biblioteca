using Microsoft.EntityFrameworkCore;
using ApiBiblioteca.Modelos;

namespace ApiBiblioteca.Context
{
    public class ApplicationDBContext : DbContext //:dbcontext para el contexto, archivo de contexto. es el intermediario entr e el modelo y la bd
    {
        //DbContext
        //indicar modelos con los que se trabjara
        //DbSet : propiedad que representa una tabla
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options) //ctor permite recibir parametros de afuera, parametros para el objeto
        {
        
        }

        public DbSet<Autor> Autor { get; set; }
        public DbSet<Libro> Libro { get; set; }


    }
    
}
