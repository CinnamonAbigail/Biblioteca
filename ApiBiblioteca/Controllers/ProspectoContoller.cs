using ApiBiblioteca.Context;
using ApiBiblioteca.Dto;
using ApiBiblioteca.Modelos;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
 
namespace ApiBiblioteca.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProspectoController : ControllerBase
    {
        private readonly ApplicationDBContextCRM _context;

        //Esa línea declara un campo privado y de solo lectura llamado _mapper,
        //que guarda una instancia de IMapper usada para mapear objetos con AutoMapper.
        private readonly IMapper _mapper;
        // Inyección de dependencias, para usar cualquier modelo

        public ProspectoController(ApplicationDBContextCRM context, IMapper mapper) // Constructor del controlador
        {
            _context = context;   // Asigna el contexto de base de datos (para acceder a las tablas)
            _mapper = mapper;     // Asigna el objeto AutoMapper (para convertir entre entidades y DTOs)
        }

        [HttpGet] // Indica que este método responde a solicitudes HTTP GET
        public async Task<ActionResult<List<ProspectoDTO>>> Get() // Método asíncrono que devuelve una lista de ProspectoDTO
        {
            var prospectos = await _context.Prospectos.ToListAsync(); // Obtiene todos los registros de la tabla "Prospectos" de forma asíncrona
            return _mapper.Map<List<ProspectoDTO>>(prospectos);       // Convierte la lista de entidades Prospecto a una lista de DTOs y la devuelve
        }

        [HttpGet("{id:int}", Name = "ObtenerProspecto")] // Define una ruta GET que recibe un parámetro 'id' de tipo entero y asigna el nombre 'ObtenerProspecto' a la acción.
        public async Task<ActionResult<ProspectoDTO>> Get(int id) // Método asíncrono que devuelve un solo ProspectoDTO según el id
        {
            var prospecto = await _context.Prospectos.FirstOrDefaultAsync(x => x.Id == id); // Busca el primer registro cuyo Id coincida con el parámetro recibido

            if (prospecto == null)                       // Si no se encuentra ningún registro con ese Id...
                return NotFound("Registro no encontrado."); // Devuelve una respuesta 404 con el mensaje "Registro no encontrado."

            return _mapper.Map<ProspectoDTO>(prospecto); // Si lo encuentra, convierte la entidad Prospecto a un DTO y la devuelve
        }

        [HttpPost] // Define el método HTTP POST para esta acción.
        public async Task<ActionResult> Post([FromBody] ProspectoCreaDto prospectoCreaDTO) // Acción POST que recibe un objeto 'prospectoCreaDTO' en el cuerpo de la solicitud.
        {
            // Verifica si ya existe un prospecto con el mismo nombre.
            var existe = await _context.Prospectos.AnyAsync(x => x.Nombre == prospectoCreaDTO.Nombre);
            if (existe)
                return BadRequest("No se puede insertar un prospecto sin asignarle al menos un agente."); // Si ya existe, devuelve un error indicando que debe tener al menos un agente asignado.

            // Obtengo la intersección entre los agentes recibidos e ids de la base de datos.
            var agentesIds = await _context.Agentes.Where(x => prospectoCreaDTO.AgentesIds.Contains(x.Id)) // Filtra los agentes que coinciden con los ids proporcionados.
                .Select(x => x.Id).ToListAsync(); // Obtiene solo los ids de los agentes que existen en la base de datos.

            // Asegura que los ids de agentes realmente existan en la base de datos.
            if (agentesIds.Count != prospectoCreaDTO.AgentesIds.Count)
                return BadRequest("Se ingresó al menos un agente que no existe."); // Si hay un agente que no existe en la base de datos, devuelve un error.

            var prospecto = _mapper.Map<Prospecto>(prospectoCreaDTO); // Mapea el DTO de creación de prospecto a un modelo de 'Prospecto'.
            AsignarOrdenAgentes(prospecto); // Asigna los agentes al prospecto según una lógica interna definida en 'AsignarOrdenAgentes'.

            _context.Prospectos.Add(prospecto); // Añade el nuevo prospecto a la colección de prospectos en el contexto.

            await _context.SaveChangesAsync(); // Guarda los cambios en la base de datos de manera asincrónica.

            var prospectoDTO = _mapper.Map<ProspectoDTO>(prospecto); // Mapea el prospecto creado a un DTO de salida (ProspectoDTO).

            // Devuelve una respuesta de éxito con la ruta para obtener el prospecto recién creado.
            return CreatedAtRoute("ObtenerProspecto", new { id = prospecto.Id }, prospectoDTO);
        }

        [HttpPut("{id:int}")] // Define un endpoint HTTP PUT que acepta un ID entero en la URL.
                              // 0 referencias // Un comentario de la IDE que indica que este método no es llamado en otro lugar.
        public async Task<ActionResult> Put(int id, ProspectoCreaDto prospectoCreacionDTO) // Define un método asíncrono que recibe un ID y un objeto DTO para la creación.
        {
            var prospecto = await _context.Prospectos.Include(x => x.AgentesProspectos).FirstOrDefaultAsync(x => x.Id == id); // Busca en la base de datos un prospecto por su ID, incluyendo sus agentes relacionados.

            if (prospecto == null) // Verifica si el prospecto fue encontrado.
                return NotFound("El prospecto no existe"); // Si no se encuentra, devuelve un error 404 (Not Found).

            prospecto = _mapper.Map(prospectoCreacionDTO, prospecto); // Mapea las propiedades del DTO al objeto prospecto existente.

            AsignarOrdenAgentes(prospecto); // Llama a un método para asignar un orden a los agentes del prospecto.

            _context.Prospectos.Update(prospecto); // Marca el objeto prospecto para ser actualizado en la base de datos.

            await _context.SaveChangesAsync(); // Guarda los cambios de la actualización en la base de datos.

            return NoContent(); // Devuelve una respuesta 204 (No Content) indicando que la operación fue exitosa pero no hay contenido que devolver.
        }

        [HttpDelete("{id:int}")]
        // Atributo que define un endpoint para una solicitud HTTP DELETE. La ruta espera un ID entero.

        // 0 referencias
        // Comentario del IDE que indica que este método no se llama en el código.

        public async Task<ActionResult> Delete(int id)
        // Define un método asíncrono llamado 'Delete' que recibe un ID y devuelve un tipo 'ActionResult'.

        {
            var existeProspecto = await _context.Prospectos.AnyAsync(x => x.Id == id);
            // Busca de forma asíncrona en la base de datos para verificar si existe un prospecto con el ID proporcionado.

            if (!existeProspecto)
                // Si el prospecto no existe...

                return NotFound("El prospecto no existe");
            // ...devuelve un error HTTP 404 (Not Found) con un mensaje de error.

            _context.Prospectos.Remove(new Prospecto { Id = id });
            // Marca un nuevo objeto 'Prospecto' con el ID especificado para ser eliminado de la base de datos. Esto es una optimización, ya que no se carga la entidad completa antes de eliminarla.

            await _context.SaveChangesAsync();
            // Guarda de forma asíncrona los cambios en la base de datos, ejecutando la sentencia SQL de DELETE.

            return NoContent();
            // Devuelve una respuesta HTTP 204 (No Content), que indica que la operación de eliminación fue exitosa.
        }


        // Método privado para asignar el valor de 'Orden' a la relación AgenteProspecto.
        private void AsignarOrdenAgentes(Prospecto prospecto)
        {
            // Itera sobre la lista de relaciones AgenteProspecto.
            for (int i = 0; i < prospecto.AgentesProspectos.Count; i++)
            {
                // Asigna el índice (i) como el valor de Orden.
                prospecto.AgentesProspectos[i].Orden = i;
            }
        }

    }
}