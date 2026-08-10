using DataAccessObject;
using DataTransferObject.Dto;
using System.Linq;
using System.Collections.Generic;

namespace DataTransferObject.Assembler
{

    /// <summary>
    /// Assembler for <see cref="ProcesoSancionAmpliacionPlazo"/> and <see cref="ProcesoSancionAmpliacionPlazoDto"/>.
    /// </summary>
    public static partial class ProcesoSancionAmpliacionPlazoAssembler
    {
        /// <summary>
        /// Invoked when <see cref="ToDTO"/> operation is about to return.
        /// </summary>
        /// <param name="dto"><see cref="ProcesoSancionAmpliacionPlazoDto"/> converted from <see cref="ProcesoSancionAmpliacionPlazo"/>.</param>
        static partial void OnDTO(this ProcesoSancionAmpliacionPlazo entity, ProcesoSancionAmpliacionPlazoDto dto);

        /// <summary>
        /// Invoked when <see cref="ToEntity"/> operation is about to return.
        /// </summary>
        /// <param name="entity"><see cref="ProcesoSancionAmpliacionPlazo"/> converted from <see cref="ProcesoSancionAmpliacionPlazoDto"/>.</param>
        static partial void OnEntity(this ProcesoSancionAmpliacionPlazoDto dto, ProcesoSancionAmpliacionPlazo entity);

        /// <summary>
        /// Converts this instance of <see cref="ProcesoSancionAmpliacionPlazoDto"/> to an instance of <see cref="ProcesoSancionAmpliacionPlazo"/>.
        /// </summary>
        /// <param name="dto"><see cref="ProcesoSancionAmpliacionPlazoDto"/> to convert.</param>
        public static ProcesoSancionAmpliacionPlazo ToEntity(this ProcesoSancionAmpliacionPlazoDto dto)
        {
            if (dto == null) return null;

            var entity = new ProcesoSancionAmpliacionPlazo();

            entity.ProcesoSancionAmpliacionPlazoId = dto.ProcesoSancionAmpliacionPlazoId;
            entity.ProcesoSancionId = dto.ProcesoSancionId;
            entity.ProcesoSancionAmpliacionPlazoTipoId = dto.ProcesoSancionAmpliacionPlazoTipoId;
            entity.DiasAmpliacionPdc = dto.DiasAmpliacionPdc;
            entity.DiasAmpliacionDescargos = dto.DiasAmpliacionDescargos;
            entity.FechaRegistro = dto.FechaRegistro;
            entity.EstadoRegistro = dto.EstadoRegistro;
            entity.UsuarioId = dto.UsuarioId;
            dto.OnEntity(entity);

            return entity;
        }

        /// <summary>
        /// Converts this instance of <see cref="ProcesoSancionAmpliacionPlazo"/> to an instance of <see cref="ProcesoSancionAmpliacionPlazoDto"/>.
        /// </summary>
        /// <param name="entity"><see cref="ProcesoSancionAmpliacionPlazo"/> to convert.</param>
        public static ProcesoSancionAmpliacionPlazoDto ToDTO(this ProcesoSancionAmpliacionPlazo entity)
        {
            if (entity == null) return null;

            var dto = new ProcesoSancionAmpliacionPlazoDto();

            dto.ProcesoSancionAmpliacionPlazoId = entity.ProcesoSancionAmpliacionPlazoId;
            dto.ProcesoSancionId = entity.ProcesoSancionId;
            dto.ProcesoSancionAmpliacionPlazoTipoId = entity.ProcesoSancionAmpliacionPlazoTipoId;
            dto.DiasAmpliacionPdc = entity.DiasAmpliacionPdc;
            dto.DiasAmpliacionDescargos = entity.DiasAmpliacionDescargos;
            dto.FechaRegistro = entity.FechaRegistro;
            dto.EstadoRegistro = entity.EstadoRegistro;
            dto.UsuarioId = entity.UsuarioId;
            entity.OnDTO(dto);

            return dto;
        }

        /// <summary>
        /// Converts each instance of <see cref="ProcesoSancionAmpliacionPlazoDto"/> to an instance of <see cref="ProcesoSancionAmpliacionPlazo"/>.
        /// </summary>
        /// <param name="dtos"></param>
        /// <returns></returns>
        public static List<ProcesoSancionAmpliacionPlazo> ToEntities(this IEnumerable<ProcesoSancionAmpliacionPlazoDto> dtos)
        {
            if (dtos == null) return null;

            return dtos.Select(e => e.ToEntity()).ToList();
        }

        /// <summary>
        /// Converts each instance of <see cref="ProcesoSancionAmpliacionPlazo"/> to an instance of <see cref="ProcesoSancionAmpliacionPlazoDto"/>.
        /// </summary>
        /// <param name="entities"></param>
        /// <returns></returns>
        public static List<ProcesoSancionAmpliacionPlazoDto> ToDTOs(this IEnumerable<ProcesoSancionAmpliacionPlazo> entities)
        {
            if (entities == null) return null;

            return entities.Select(e => e.ToDTO()).ToList();
        }

    }
}