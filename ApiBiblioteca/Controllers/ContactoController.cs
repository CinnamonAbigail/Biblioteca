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
    public class ContactoController : ControllerBase
    {
        private readonly ApplicationDBContextCRM _context;

        private readonly IMapper _mapper;
        // Inyección de dependencias, para usar cualquier modelo

        public ContactoController(ApplicationDBContextCRM context, IMapper mapper) // Constructor del controlador
        {
            _context = context;   // Asigna el contexto de base de datos (para acceder a las tablas)
            _mapper = mapper;     // Asigna el objeto AutoMapper (para convertir entre entidades y DTOs)
        }
        // Indica que este método responderá a las solicitudes HTTP GET.
        [HttpGet]
        // Método asincrónico que devuelve una lista de ContactoDTO asociados a un prospecto.
        public async Task<ActionResult<List<ContactoDTO>>> Get(int prospectoId)
        {
            // Busca si existe un prospecto con el ID recibido.
            var existeProspecto = await _context.Prospectos.AnyAsync(x => x.Id == prospectoId);

            // Si no existe, devuelve un mensaje de error (404 Not Found).
            if (!existeProspecto)
                return NotFound("El prospecto no existe");

            // Obtiene todos los contactos asociados al prospecto especificado.
            var contactos = await _context.Contactos.Where(x => x.ProspectoId == prospectoId).ToListAsync();

            // Convierte la lista de entidades Contacto a una lista de ContactoDTO usando AutoMapper.
            return _mapper.Map<List<ContactoDTO>>(contactos);
        }


        [HttpPost] // Define el método HTTP POST para esta acción.
        public async Task<ActionResult> Post(int prospectoId, ContactoCreaDTO contactoCreaDTO) // Acción POST que recibe el 'prospectoId' y un objeto 'contactoCreaDTO' en el cuerpo de la solicitud.
        {
            // Verifica si el prospecto con el ID proporcionado existe.
            var existeProspecto = await _context.Prospectos.AnyAsync(x => x.Id == prospectoId);
            if (!existeProspecto)
                return NotFound("El prospecto no existe"); // Si el prospecto no existe, devuelve un error 404 con el mensaje "El prospecto no existe".

            // Mapea el DTO de creación de contacto a un modelo de 'Contacto'.
            var contacto = _mapper.Map<Contacto>(contactoCreaDTO);
            contacto.ProspectoId = prospectoId; // Asocia el contacto con el prospecto mediante el 'prospectoId'.

            _context.Contactos.Add(contacto); // Añade el nuevo contacto a la colección de contactos en el contexto.
            await _context.SaveChangesAsync(); // Guarda los cambios en la base de datos de manera asincrónica.

            // Mapea el contacto creado a un DTO de salida (ContactoDTO).
            var contactoDTO = _mapper.Map<ContactoDTO>(contacto);

            // Devuelve una respuesta de éxito con la ruta para obtener el contacto recién creado.
            return CreatedAtRoute("ObtenerContacto", new { id = contacto.Id, prospectoId = prospectoId }, contactoDTO);
        }

        [HttpPut("{id:int}")]
        // Este atributo define el tipo de solicitud HTTP y la ruta del endpoint. 'HttpPut' indica que es para actualizar un recurso existente, y "{id:int}" especifica que la URL debe incluir un identificador numérico entero.

        // 0 referencias
        // Este es un comentario generado por el IDE (como Visual Studio) que indica que este método no está siendo llamado desde ningún otro lugar del proyecto. No es parte del código ejecutable.

        public async Task<ActionResult> Put(int id, int prospectoId, ContactoCreaDTO contactoCreacionDTO)
        // Define un método público y asíncrono para manejar la solicitud PUT. Recibe el 'id' del contacto a actualizar de la URL, el 'prospectoId' (que es un parámetro de la URL, aunque no se ve en el atributo de ruta, probablemente se pasa en el cuerpo o como query param) y el 'contactoCreacionDTO' (un objeto con los datos del contacto a crear/actualizar). El tipo de retorno es 'ActionResult', lo cual permite devolver diferentes tipos de respuestas HTTP.

        {
            var existeProspecto = await _context.Prospectos.AnyAsync(x => x.Id == prospectoId);
            // Usa Entity Framework Core para consultar de forma asíncrona la base de datos y verificar si un prospecto con el 'prospectoId' existe. 'AnyAsync' es muy eficiente porque solo verifica la existencia, sin cargar toda la entidad.

            if (!existeProspecto)
                // Evalúa si la variable 'existeProspecto' es falsa.

                return NotFound($"El prospecto con id {prospectoId} no existe");
            // Si el prospecto no existe, devuelve una respuesta HTTP 404 (NotFound) con un mensaje claro, indicando la razón por la que la operación no puede continuar.

            var existeContacto = await _context.Contactos.AnyAsync(x => x.Id == id);
            // Similar a la línea anterior, verifica si el contacto que se intenta actualizar (usando el 'id' de la URL) existe en la base de datos.

            if (!existeContacto)
                // Si el contacto a actualizar no existe...

                return NotFound($"El contacto con id {id} no existe");
            // ...devuelve otra respuesta HTTP 404 para indicar que el recurso que se desea modificar no fue encontrado.

            var contacto = _mapper.Map<Contacto>(contactoCreacionDTO);
            // Utiliza una librería de mapeo (como AutoMapper) para convertir los datos del objeto 'contactoCreacionDTO' (que viene de la solicitud) a un objeto 'Contacto' (que es la entidad del modelo de la base de datos).

            contacto.Id = id;
            // Asigna el 'id' obtenido de la URL al objeto 'contacto'. Esto es crucial para que Entity Framework sepa qué registro actualizar.

            contacto.ProspectoId = prospectoId;
            // Asigna el 'prospectoId' al objeto 'contacto', asegurando la relación entre ambas entidades.

            _context.Contactos.Update(contacto);
            // Informa a Entity Framework que el estado de la entidad 'contacto' ha sido modificado. Esto prepara la entidad para ser actualizada en la base de datos cuando se guarden los cambios.

            await _context.SaveChangesAsync();
            // Guarda de forma asíncrona todos los cambios rastreados por el contexto de la base de datos. Esto genera y ejecuta la sentencia SQL de UPDATE.

            return NoContent();
            // Devuelve una respuesta HTTP 204 (No Content), que es la respuesta estándar para una solicitud PUT exitosa que no necesita devolver ningún contenido.
        }

        [HttpDelete("{id:int}")]
        // Define un endpoint para la solicitud HTTP DELETE, esperando un ID de tipo entero en la URL.

        // 0 referencias
        // Un comentario del IDE que indica que este método no es llamado por otras partes del código.

        public async Task<ActionResult> Delete(int id, int prospectoId)
        // Define un método asíncrono para eliminar un contacto. Recibe el ID del contacto y el del prospecto.

        {
            var existeContacto = await _context.Contactos.Where(x => x.ProspectoId == prospectoId).AnyAsync(x => x.Id == id);
            // Verifica de forma asíncrona si existe un contacto con el ID especificado que pertenezca al prospecto dado.

            if (!existeContacto)
                // Si el contacto no se encuentra o no coincide con el prospecto...

                return NotFound("El contacto no existe o no coincide con el prospecto especificado");
            // ...devuelve un error 404 (No Encontrado) con un mensaje.

            _context.Contactos.Remove(new Contacto { Id = id });
            // Marca el contacto con el ID especificado para ser eliminado de la base de datos.

            await _context.SaveChangesAsync();
            // Guarda los cambios de forma asíncrona, ejecutando la sentencia de eliminación.

            return NoContent();
            // Devuelve una respuesta HTTP 204 (Sin Contenido), indicando que la operación fue exitosa.
        }


    }
}