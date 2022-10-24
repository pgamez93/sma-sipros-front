using DataAccessObject;
using DataTransferObject.Dto;
using System.Collections.Generic;
using System.Linq;

namespace DataTransferObject.Assembler
{

    /// <summary>
    /// Assembler for <see cref="PreInstruccionNotificacion"/> and <see cref="PreInstruccionNotificacionDto"/>.
    /// </summary>
    public static partial class PreInstruccionNotificacionAssembler
    {
        /// <summary>
        /// Invoked when <see cref="ToDTO"/> operation is about to return.
        /// </summary>
        /// <param name="dto"><see cref="PreInstruccionNotificacionDto"/> converted from <see cref="PreInstruccionNotificacion"/>.</param>
        static partial void OnDTO(this PreInstruccionNotificacion entity, PreInstruccionNotificacionDto dto);

        /// <summary>
        /// Invoked when <see cref="ToEntity"/> operation is about to return.
        /// </summary>
        /// <param name="entity"><see cref="PreInstruccionNotificacion"/> converted from <see cref="PreInstruccionNotificacionDto"/>.</param>
        static partial void OnEntity(this PreInstruccionNotificacionDto dto, PreInstruccionNotificacion entity);

        /// <summary>
        /// Converts this instance of <see cref="PreInstruccionNotificacionDto"/> to an instance of <see cref="PreInstruccionNotificacion"/>.
        /// </summary>
        /// <param name="dto"><see cref="PreInstruccionNotificacionDto"/> to convert.</param>
        public static PreInstruccionNotificacion ToEntity(this PreInstruccionNotificacionDto dto)
        {
            if (dto == null) return null;

            var entity = new PreInstruccionNotificacion();

            entity.PreInstruccionNotificacionId = dto.PreInstruccionNotificacionId;
            entity.PreInstruccionNotificacionTipoId = dto.PreInstruccionNotificacionTipoId;
            entity.PreInstruccionFechaId = dto.PreInstruccionFechaId;
            entity.PreInstruccionEstadoId = dto.PreInstruccionEstadoId;
            entity.FechaRegistro = dto.FechaRegistro;
            entity.EstadoRegistro = dto.EstadoRegistro;
            entity.UsuarioId = dto.UsuarioId;

            dto.OnEntity(entity);

            return entity;
        }

        /// <summary>
        /// Converts this instance of <see cref="PreInstruccionNotificacion"/> to an instance of <see cref="PreInstruccionNotificacionDto"/>.
        /// </summary>
        /// <param name="entity"><see cref="PreInstruccionNotificacion"/> to convert.</param>
        public static PreInstruccionNotificacionDto ToDTO(this PreInstruccionNotificacion entity)
        {
            if (entity == null) return null;

            var dto = new PreInstruccionNotificacionDto();

            dto.PreInstruccionNotificacionId = entity.PreInstruccionNotificacionId;
            dto.PreInstruccionNotificacionTipoId = entity.PreInstruccionNotificacionTipoId;
            dto.PreInstruccionFechaId = entity.PreInstruccionFechaId;
            dto.PreInstruccionEstadoId = entity.PreInstruccionEstadoId;
            dto.FechaRegistro = entity.FechaRegistro;
            dto.EstadoRegistro = entity.EstadoRegistro;
            dto.UsuarioId = entity.UsuarioId;

            entity.OnDTO(dto);

            return dto;
        }

        /// <summary>
        /// Converts each instance of <see cref="PreInstruccionNotificacionDto"/> to an instance of <see cref="PreInstruccionNotificacion"/>.
        /// </summary>
        /// <param name="dtos"></param>
        /// <returns></returns>
        public static List<PreInstruccionNotificacion> ToEntities(this IEnumerable<PreInstruccionNotificacionDto> dtos)
        {
            if (dtos == null) return null;

            return dtos.Select(e => e.ToEntity()).ToList();
        }

        /// <summary>
        /// Converts each instance of <see cref="PreInstruccionNotificacion"/> to an instance of <see cref="PreInstruccionNotificacionDto"/>.
        /// </summary>
        /// <param name="entities"></param>
        /// <returns></returns>
        public static List<PreInstruccionNotificacionDto> ToDTOs(this IEnumerable<PreInstruccionNotificacion> entities)
        {
            if (entities == null) return null;

            return entities.Select(e => e.ToDTO()).ToList();
        }

    }
}