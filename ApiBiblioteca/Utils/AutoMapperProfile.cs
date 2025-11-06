using ApiBiblioteca.Dto;
using ApiBiblioteca.Modelos;
using AutoMapper;
// Importa las librerías necesarias para usar AutoMapper y las clases DTO y Entidades.

namespace ApiBiblioteca.Utils
{
    public class AutoMapperProfile : Profile 
    // Define una clase de perfil para configurar los mapeos de AutoMapper.
    {
        public AutoMapperProfile()
        {
            // Aquí van las reglas de mapeo <origen, destino>

            CreateMap<AgenteCreaDTO, Agente>();
            //mapea de AgenteCreaDTO a Agente.
            CreateMap<Agente, AgenteDTO>();

            // Define la regla de mapeo para la conversión del DTO de creación de Prospecto a la entidad Prospecto.
            CreateMap<ProspectoCreaDto, Prospecto>()
                // Personaliza el mapeo para la propiedad AgentesProspectos (la relación muchos a muchos).
                // Esto asegura que la lista de IDs de Agentes en el DTO se convierta en una lista de entidades AgenteProspecto.
                .ForMember(x => x.AgentesProspectos, options => options.MapFrom(MapIntToAgenteProspecto));
            
            //CreateMap<ProspectoCreaDto, Prospecto>();
            CreateMap<Prospecto, ProspectoDTO>();    //mapea de Agente a AgenteDTO, mapea del original al dto

           
            //mapea de Contactocreadto a contacto
            CreateMap<ContactoCreaDTO, Contacto>();
            CreateMap<Contacto, ContactoCreaDTO>(); //mapea del original al dto
        }
        // Método auxiliar privado que realiza la lógica de mapeo de los IDs a la entidad de unión AgenteProspecto.
        // Recibe el DTO de creación y la entidad Prospecto (aunque esta última no se utiliza en el cuerpo actual).
        private List<AgenteProspecto> MapIntToAgenteProspecto(ProspectoCreaDto prospectoCreacionDTO, Prospecto prospecto)
        {
            // Inicializa la lista que contendrá las entidades de unión AgenteProspecto a devolver.
            List<AgenteProspecto> response = new List<AgenteProspecto>();

            // Verifica si la lista de IDs de Agentes en el DTO es nula (no se enviaron IDs).
            if (prospectoCreacionDTO.AgentesIds != null)
                // Si es nula, devuelve la lista vacía inmediatamente.
                return response;

            // Itera sobre cada ID de Agente recibido en el DTO.
            foreach (int id in prospectoCreacionDTO.AgentesIds)
            {
                // Crea una nueva entidad AgenteProspecto por cada ID.
                // Solo asigna el AgenteId; el ProspectoId se establecerá automáticamente por EF Core
                // cuando esta lista se asigne a la entidad Prospecto y se guarde.
                response.Add(new AgenteProspecto { AgenteId = id });
            }

            // Devuelve la lista de entidades AgenteProspecto que serán asignadas al nuevo Prospecto.
            return response;
        }
    }
}
