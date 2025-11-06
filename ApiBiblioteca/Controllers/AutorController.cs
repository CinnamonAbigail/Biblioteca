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
    public class AutorController : ControllerBase
    {
        //alucion a la relacion que ya creamos de autor y libros
        private readonly ApplicationDBContext _context; //utilizar el contexto (el contexto nos permite leer la cadena de conexion)
        public AutorController(ApplicationDBContext context)
        {
            _context = context;
        }
        [HttpGet] //metodo get: la respuesta sera
        public ActionResult<IEnumerable<Autor>> Get()
        {
            //devuelve todos los autores ademas de la relacion con los libros
            return _context.Autor.Include(x => x.Libros).ToList();
        }

        //metodo con parametro id, 
        [HttpGet("{id}", Name = "ObtenerAutor")]
        public ActionResult<Autor> Get(int id)
        {
            var autor = _context.Autor.Include(x => x.Libros).FirstOrDefault(x => x.Id == id);
            if(autor == null)
            {
                //si el autor es nulo eevuelve not found
                return NotFound();
            }
            return autor;
        }
        [HttpPost] //almacenar datos de un formulario, almacenar en el modelo autor
        public ActionResult Post([FromBody] Autor autor)
        {
            _context.Autor.Add(autor); //adicionar datos del autor
            _context.SaveChanges(); //adicionar cambios en  la bd

            //devolver el id del autor como nuevo registro creado en la bd
            return new CreatedAtRouteResult("ObtenerAutor", new { id = autor.Id }, autor);
        }

        //metodo put
        [HttpPut("{id}")] //obtener id para actualizar 

        public ActionResult Put([FromBody] Autor autor, int id)
        {
            if(id != autor.Id) //validar que el paraemtro coincida con el id
            {
                return BadRequest();
            }

            //permite decirle al entity framework que el objeto autor
            //debe actualizarse en la bd (modified)
            _context.Entry(autor).State = EntityState.Modified; 

            _context.SaveChanges(); //ejecutar el pdate
            return Ok(); //codgio 200
        }

        [HttpDelete("{id}")] //obtener id para usar el metodo delete
        public ActionResult<Autor> Delete(int id)
        {
            //buscar el primer id de autor que coincida con el registro
            var autor = _context.Autor.FirstOrDefault(x=>x.Id == id);

            if(autor == null)
            {
                return NotFound();
            }
            //tambien puede usarse context.Autor.Remove(autor);
            _context.Entry(autor).State = EntityState.Deleted; //borrar registro
            _context.SaveChanges(); //ejecutar query
            return autor;
        }
    }
}
