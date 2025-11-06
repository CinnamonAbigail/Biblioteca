using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ApiBiblioteca.Context;
using Microsoft.EntityFrameworkCore;
using ApiBiblioteca.Modelos;
using ApiBiblioteca.Controllers;


namespace ApiBiblioteca.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibroController : ControllerBase
    {
        private readonly ApplicationDBContext _context; //variable para acceder al conteto de la bd

        public LibroController(ApplicationDBContext context) //constructor que recibe el cotexto y lo asugna
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult<List<Libro>> Get()
        {
            var libros = _context.Libro.Include(x => x.Autor).ToList();
            return libros;
        }

        //define una ruta HTTP GET con un parámetro 'id' en la URL. Le da el nombre "ObtenerLibro" a esta ruta.
        [HttpGet("{id}", Name = "ObtenerLibro")]
        public ActionResult<Libro> Get(int id) // Método GET que devuelve un solo libro según el ID recibido.
        {
            var libro = _context.Libro.Include(x => x.Autor).FirstOrDefault(x => x.Id == id);

            if (libro == null)
            {
                return NotFound();
            }

            //si se encuentra el libro, lo retorna como resultado.
            return libro;
        }

        [HttpPost] 
        public ActionResult Post([FromBody] Libro libro) //recibe un nuevo libro desde el cuerpo de la peticion para crear un nuevo libro
        {
            _context.Libro.Add(libro);

            //guarda los cambios en la base de datos 
            _context.SaveChanges();

            //retorna un resultado 201 Created, usando la ruta "ObtenerLibro" para generar la URL del nuevo recurso creado.

            //crea el libro, retorna un codigo 201, incluye la resuetsa del libro recien creadi y proporciona la URl para cnsultar el registro
            return new CreatedAtRouteResult("ObtenerLibro", new { id = libro.Id }, libro);
        }

        //define una ruta HTTP PUT con un parámetro {id} para la URL
        [HttpPut("{id}")]
        public ActionResult Put([FromBody] Libro libro, int id) //método PUT para actualizar un libro
        {
            //si el ID de la URL no coincide con el ID del libro recibido en el cuerpo, retorna BadRequest (400)
            if (id != libro.Id)
            {
                return BadRequest();
            }

            //marca el objeto libro como modificado para que EntityFramework Core actualice sus valores en la base de datos
            _context.Entry(libro).State = EntityState.Modified;
            _context.SaveChanges();

            //devuelve un resultado 200 OK indicando que se actualizó correctamente
            return Ok();
        }


    }

}
