using System;
using DataTransferObject.Dto;
using DataTransferObject.Model;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla MedidaProvisional.
    /// </summary>
    interface IMedidaProvisional
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla MedidaProvisional.
        /// </summary>
        /// <param name="id">Identificador de la tabla MedidaProvisional.</param>
        /// <returns></returns>
        Boolean Exists(int id);

        /// <summary>
        /// Función que retorna un registro de la tabla MedidaProvisional.
        /// </summary>
        /// <param name="id">Identificador de la tabla MedidaProvisional.</param>
        /// <returns></returns>
        MedidaProvisionalDto GetById(int id);

        /// <summary>
        /// Función que retorna el resumen completo de una medida provisional determinado.
        /// </summary>
        /// <param name="id">Identificador de la tabla MedidaProvisional.</param>
        DatoMedidaProvisional ResumenCompleto(int id);

        /// <summary>
        /// Función que retorna un listado de registros de MP filtrados a través de un buscador.
        /// </summary>
        /// <param name="nombre">Nombre de la unidad fiscalizable.</param>
        /// <param name="listadoRegion">Listado de regiones filtradas.</param>
        /// <param name="listadoComuna">Listado de comunas filtradas.</param>
        /// <param name="expediente">Expediente de Fiscalización.</param>
        /// <param name="expedienteProcesoSancion">Expediente Proceso Sancionatorio</param>
        /// <returns></returns>
        IList<DatoMedidaProvisional> BuscarMedidaProvisional(string nombre, int[] listadoRegion, int[] listadoComuna, string expediente, string expedienteProcesoSancion);
    }
}