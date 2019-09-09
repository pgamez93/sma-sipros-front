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
        /// Obtiene un proceso sancion bitacora segun el id de proceso sancion, titulo, hito= true, estadoRegistro true
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="titulo">Título del hito.</param>
        /// <returns></returns>
        ProcesoSancionBitacoraDto Get(int procesoSancionId, string titulo);

        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionBitacora.
        /// </summary>
        /// <param name="procesoSancionBitacoraDto">Objeto ProcesoSancionBitacoraDto.</param>
        /// <returns></returns>
        ProcesoSancionBitacoraDto Add(ProcesoSancionBitacoraDto procesoSancionBitacoraDto);

        /// <summary>
        /// Función que se encarga de actualizar un registro de la tabla ProcesoSancionBitacora.
        /// </summary>
        /// <param name="procesoSancionBitacoraDto">Objeto ProcesoSancionBitacoraDto.</param>
        void Update(ProcesoSancionBitacoraDto procesoSancionBitacoraDto);

        /// <summary>
        /// Función que retorna una bitácora de hitos asociados a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="id">Identificador del proceso sancionatorio.</param>
        /// <returns></returns>
        IList<ProcesoSancionBitacoraDto> FetchAllByHito(int id);
    }
}