using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ProcesoSancionBitacora.
    /// </summary>
    interface IProcesoSancionBitacora
    {
        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionBitacora.
        /// </summary>
        /// <param name="procesoSancionBitacoraDto">Objeto ProcesoSancionBitacoraDto.</param>
        /// <returns></returns>
        ProcesoSancionBitacoraDto Add(ProcesoSancionBitacoraDto procesoSancionBitacoraDto);

        /// <summary>
        /// Función que retorna una bitácora de hitos asociados a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="id">Identificador del proceso sancionatorio.</param>
        /// <returns></returns>
        IList<ProcesoSancionBitacoraDto> FetchAllByHito(int id);

        ProcesoSancionBitacoraDto Get(int procesoSancionId, string titulo);

        void update(ProcesoSancionBitacoraDto procesoSancionBitacoraDto);
    }
}