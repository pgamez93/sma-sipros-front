using DataAccessObject;
using DataTransferObject.Dto;
using System.Collections.Generic;
using System.Linq;

namespace DataTransferObject.Assembler
{

    /// <summary>
    /// Assembler for <see cref="PreInstruccionNotificacionTipo"/> and <see cref="PreInstruccionNotificacionTipoDto"/>.
    /// </summary>
    public static partial class PreInstruccionNotificacionTipoAssembler
    {
        /// <summary>
        /// Invoked when <see cref="ToDTO"/> operation is about to return.
        /// </summary>
        /// <param name="dto"><see cref="PreInstruccionNotificacionTipoDto"/> converted from <see cref="PreInstruccionNotificacionTipo"/>.</param>
        static partial void OnDTO(this PreInstruccionNotificacionTipo entity, PreInstruccionNotificacionTipoDto dto);

        /// <summary>
        /// Invoked when <see cref="ToEntity"/> operation is about to return.
        /// </summary>
        /// <param name="entity"><see cref="PreInstruccionNotificacionTipo"/> converted from <see cref="PreInstruccionNotificacionTipoDto"/>.</param>
        static partial void OnEntity(this PreInstruccionNotificacionTipoDto dto, PreInstruccionNotificacionTipo entity);

        /// <summary>
        /// Converts this instance of <see cref="PreInstruccionNotificacionTipoDto"/> to an instance of <see cref="PreInstruccionNotificacionTipo"/>.
        /// </summary>
        /// <param name="dto"><see cref="PreInstruccionNotificacionTipoDto"/> to convert.</param>
        public static PreInstruccionNotificacionTipo ToEntity(this PreInstruccionNotificacionTipoDto dto)
        {
            if (dto == null) return null;

            var entity = new PreInstruccionNotificacionTipo();

            entity.PreInstruccionNotificacionTipoId = dto.PreInstruccionNotificacionTipoId;
            entity.GlosaPreInstruccionNotificacionTipo = dto.GlosaPreInstruccionNotificacionTipo;
            entity.EstadoRegistro = dto.EstadoRegistro;

            dto.OnEntity(entity);

            return entity;
        }

        /// <summary>
        /// Converts this instance of <see cref="PreInstruccionNotificacionTipo"/> to an instance of <see cref="PreInstruccionNotificacionTipoDto"/>.
        /// </summary>
        /// <param name="entity"><see cref="PreInstruccionNotificacionTipo"/> to convert.</param>
        public static PreInstruccionNotificacionTipoDto ToDTO(this PreInstruccionNotificacionTipo entity)
        {
            if (entity == null) return null;

            var dto = new PreInstruccionNotificacionTipoDto();

            dto.PreInstruccionNotificacionTipoId = entity.PreInstruccionNotificacionTipoId;
            dto.GlosaPreInstruccionNotificacionTipo = entity.GlosaPreInstruccionNotificacionTipo;
            dto.EstadoRegistro = entity.EstadoRegistro;

            entity.OnDTO(dto);

            return dto;
        }

        /// <summary>
        /// Converts each instance of <see cref="PreInstruccionNotificacionTipoDto"/> to an instance of <see cref="PreInstruccionNotificacionTipo"/>.
        /// </summary>
        /// <param name="dtos"></param>
        /// <returns></returns>
        public static List<PreInstruccionNotificacionTipo> ToEntities(this IEnumerable<PreInstruccionNotificacionTipoDto> dtos)
        {
            if (dtos == null) return null;

            return dtos.Select(e => e.ToEntity()).ToList();
        }

        /// <summary>
        /// Converts each instance of <see cref="PreInstruccionNotificacionTipo"/> to an instance of <see cref="PreInstruccionNotificacionTipoDto"/>.
        /// </summary>
        /// <param name="entities"></param>
        /// <returns></returns>
        public static List<PreInstruccionNotificacionTipoDto> ToDTOs(this IEnumerable<PreInstruccionNotificacionTipo> entities)
        {
            if (entities == null) return null;

            return entities.Select(e => e.ToDTO()).ToList();
        }

    }
}