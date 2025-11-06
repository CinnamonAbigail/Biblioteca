using ApiBiblioteca.Context;
using ApiBiblioteca.Dto;
using ApiBiblioteca.Modelos;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Cors;

namespace ApiBiblioteca.Controllers

{
    [EnableCors("NuevaPolitica")]
    // Este atributo aplica la política de CORS nombrada "NuevaPolitica" a todo este controlador.
    // Todas las acciones (endpoints) de esta clase ahora seguirán las reglas de esa política.

    [Route("api/[controller]")]
    [ApiController]
    public class AgenteController : ControllerBase
    {
        private readonly ApplicationDBContextCRM _context; //variable para acceder al conteto de la bd
        private readonly IMapper _mapper; //

        public AgenteController(ApplicationDBContextCRM context, IMapper mapper) //constructor que recibe el cotexto y lo asugna
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet] //metodo get: la respuesta sera
        //OBTENER LA LISTA DE AGENTES desde la bd (con el list)
        public async Task<ActionResult<List<AgenteDTO>>> Get()
        {
            var agentes = await _context.Agentes.ToListAsync();
            //return: convertir la lista de entidades a una lista de DTOs,
            //para lograr recibir los campos de agentedto
            return _mapper.Map<List<AgenteDTO>>(agentes);
        }

        //metodo get para un registro particular
        [HttpGet("{id:int}", Name = "ObtenerAgentes")] // Define una ruta GET que recibe un parámetro 'id' de tipo entero y asigna el nombre 'ObtenerAgentes' a la acción.

        public async Task<ActionResult<AgenteDTO>> Get(int id)
        {
            var agente = await _context.Agentes.FirstOrDefaultAsync(x => x.Id == id);
            // Busca un agente en la base de datos cuyo Id coincida con el parámetro.

            if (agente == null)
                return NotFound("Registro no encontrado."); // Si no existe, devuelve un mensaje de error 404.

            return _mapper.Map<AgenteDTO>(agente); //si existe, convierte la entidad a DTO y la devuelve.
        }

        [HttpPost] // Define el método HTTP POST para esta acción.
        public async Task<ActionResult> Post([FromBody] AgenteCreaDTO agenteCreaDTO) // Acción POST que recibe un objeto 'agenteCreaDTO' en el cuerpo de la solicitud.
        {
            // Verifica si ya existe un agente con el mismo nombre.
            var existe = await _context.Agentes.AnyAsync(x => x.Nombre == agenteCreaDTO.Nombre);
            if (existe)
                return BadRequest($"Ya existe un agente con el nombre {agenteCreaDTO.Nombre}"); // Si ya existe, devuelve un error indicando que no se puede crear un agente con ese nombre.

            // Mapea el DTO de creación de agente a un modelo de 'Agente'.
            var agente = _mapper.Map<Agente>(agenteCreaDTO);
            _context.Add(agente); // Añade el nuevo agente a la colección de agentes en el contexto.

            await _context.SaveChangesAsync(); // Guarda los cambios en la base de datos de manera asincrónica.

            // Mapea el agente creado a un DTO de salida (AgenteDTO).
            var agenteDTO = _mapper.Map<AgenteDTO>(agente);

            // Devuelve una respuesta de éxito con la ruta para obtener el agente recién creado.
            return CreatedAtRoute("ObtenerAgentes", new { id = agente.Id }, agenteDTO);
        }


        [HttpPut("{id:int}")]
        // Define un endpoint HTTP PUT con un ID.

        public async Task<ActionResult> Put(int id, AgenteCreaDTO agenteCreacionDTO)
        // Método asíncrono que actualiza un agente.

        {
            var existeAgente = await _context.Agentes.AnyAsync(x => x.Id == id);
            // Comprueba si el agente existe en la base de datos.

            if (!existeAgente)
                // Si no existe...

                return NotFound("No existe el agente");
            // ...devuelve un error 404 (No Encontrado).

            var agente = _mapper.Map<Agente>(agenteCreacionDTO);
            // Mapea los datos del DTO a la entidad Agente.

            agente.Id = id;
            // Asigna el ID al objeto agente para la actualización.

            _context.Update(agente);
            // Marca el objeto para ser actualizado en la base de datos.

            await _context.SaveChangesAsync();
            // Guarda los cambios de forma asíncrona.

            return NoContent();
            // Devuelve una respuesta 204 (Sin Contenido) de éxito.
        }


        [HttpDelete("{id:int}")]
        // Define un endpoint para la solicitud HTTP DELETE, esperando un ID de tipo entero.

        // 0 referencias
        // Un comentario del IDE que indica que este método no es llamado por otras partes del código.

        public async Task<ActionResult> Delete(int id)
        // Define un método asíncrono que recibe un ID y devuelve un resultado de acción.

        {
            var existeAgente = await _context.Agentes.AnyAsync(x => x.Id == id);
            // Verifica de forma asíncrona si existe un agente con el ID proporcionado en la base de datos.

            if (!existeAgente)
                // Si el agente no existe...

                return NotFound("El agente no existe");
            // ...devuelve un error 404 (No Encontrado) con un mensaje.

            _context.Agentes.Remove(new Agente { Id = id });
            // Marca la entidad del agente con el ID especificado para ser eliminada de la base de datos.

            await _context.SaveChangesAsync();
            // Guarda los cambios de forma asíncrona, ejecutando la sentencia de eliminación.

            return NoContent();
            // Devuelve una respuesta HTTP 204 (Sin Contenido), indicando que la operación fue exitosa.
        }

    }
}
