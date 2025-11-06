using ApiBiblioteca.Modelos;
using Microsoft.EntityFrameworkCore;

namespace ApiBiblioteca.Context
{
    public class ApplicationDBContextCRM : DbContext
    {
        public ApplicationDBContextCRM(DbContextOptions<ApplicationDBContextCRM> options) : base(options) //ctor permite recibir parametros de afuera, parametros para el objeto
        {

        }
        // Sobrescribe el método de configuración del modelo de la base de datos.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Llama al método base para ejecutar configuraciones predeterminadas.
            base.OnModelCreating(modelBuilder);

            // Comentario: Configuración de la Clave Primaria Compuesta (PK) para la entidad AgenteProspecto.
            //Configurando PK Compuesta AgenteProspecto
            // Define la clave primaria como la combinación de AgenteId y ProspectoId, creando la PK compuesta.
            modelBuilder.Entity<AgenteProspecto>().HasKey(x => new { x.AgenteId, x.ProspectoId });
        }
        // Propiedad que mapea y gestiona la tabla 'Agentes' en la base de datos.
        public DbSet<Agente> Agentes { get; set; }

        // Propiedad que mapea y gestiona la tabla 'Prospectos' en la base de datos.
        public DbSet<Prospecto> Prospectos { get; set; }

        // Propiedad que mapea y gestiona la tabla 'Contactos' en la base de datos.
        public DbSet<Contacto> Contactos { get; set; }

        // Propiedad que mapea la tabla de unión para la relación muchos a muchos.
        public DbSet<AgenteProspecto> AgentesPropectos { get; set; }
    }
}
