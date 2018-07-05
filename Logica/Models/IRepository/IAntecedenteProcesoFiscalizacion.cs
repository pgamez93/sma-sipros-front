using System;
using DataTransferObject.Dto;

namespace Logica.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla AntecedenteDenuncia.
    /// </summary>
    interface IAntecedenteProcesoFiscalizacion
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla AntecedenteProcesoFiscalizacion.
        /// </summary>
        /// <param name="id">Identificador del proceso de fiscalización.</param>
        /// <returns></returns>
        Boolean Exists(int id);

        /// <summary>
        /// Función que retorna un registro de la tabla AntecedenteProcesoFiscalizacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla AntecedenteProcesoFiscalizacion.</param>
        /// <returns></returns>
        AntecedenteProcesoFiscalizacionDto GetById(int id);

        /// <summary>
        /// Función que retorna un registro de la tabla AntecedenteProcesoFiscalizacion.
        /// </summary>
        /// <param name="id">Identificador del proceso de fiscalización.</param>
        /// <returns></returns>
        AntecedenteProcesoFiscalizacionDto GetByProcesoFiscalizacionId(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla AntecedenteProcesoFiscalizacion.
        /// </summary>
        /// <param name="antecedenteProcesoFiscalizacionDto">Objeto AntecedenteProcesoFiscalizacionDto.</param>
        /// <returns></returns>
        AntecedenteProcesoFiscalizacionDto Add(AntecedenteProcesoFiscalizacionDto antecedenteProcesoFiscalizacionDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla AntecedenteProcesoFiscalizacion.
        /// </summary>
        /// <param name="antecedenteProcesoFiscalizacionDto">Objeto AntecedenteProcesoFiscalizacionDto.</param>
        /// <returns></returns>
        AntecedenteProcesoFiscalizacionDto Update(AntecedenteProcesoFiscalizacionDto antecedenteProcesoFiscalizacionDto);
    }
}