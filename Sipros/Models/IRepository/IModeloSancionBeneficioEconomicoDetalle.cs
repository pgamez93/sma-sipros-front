using System;
using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ModeloSancionBeneficioEconomicoDetalle.
    /// </summary>
    interface IModeloSancionBeneficioEconomicoDetalle
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla ModeloSancionBeneficioEconomicoDetalle.
        /// </summary>
        /// <param name="modeloSancionBeneficioEconomicoId">Identificador de la tabla ModeloSancionBeneficioEconomico.</param>
        /// <param name="beneficioEconomicoTipoId">Identificador de la tabla BeneficioEconomicoTipo.</param>
        /// <returns></returns>
        Boolean Exists(int modeloSancionBeneficioEconomicoId, byte beneficioEconomicoTipoId);

        /// <summary>
        /// Función que retorna un registro de la tabla ModeloSancionBeneficioEconomicoDetalle.
        /// </summary>
        /// <param name="modeloSancionBeneficioEconomicoId">Identificador de la tabla ModeloSancionBeneficioEconomico.</param>
        /// <param name="beneficioEconomicoTipoId">Identificador de la tabla BeneficioEconomicoTipo.</param>
        /// <returns></returns>
        ModeloSancionBeneficioEconomicoDetalleDto Get(int modeloSancionBeneficioEconomicoId, byte beneficioEconomicoTipoId);

        /// <summary>
        /// Función que permite agregar un registro en la tabla ModeloSancionBeneficioEconomicoDetalle.
        /// </summary>
        /// <param name="modeloSancionBeneficioEconomicoDetalleDto">Objeto ModeloSancionBeneficioEconomicoDetalleDto.</param>
        /// <returns></returns>
        ModeloSancionBeneficioEconomicoDetalleDto Add(ModeloSancionBeneficioEconomicoDetalleDto modeloSancionBeneficioEconomicoDetalleDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla ModeloSancionBeneficioEconomicoDetalle.
        /// </summary>
        /// <param name="modeloSancionBeneficioEconomicoDetalleDto">Objeto ModeloSancionBeneficioEconomicoDetalleDto.</param>
        /// <returns></returns>
        ModeloSancionBeneficioEconomicoDetalleDto Update(ModeloSancionBeneficioEconomicoDetalleDto modeloSancionBeneficioEconomicoDetalleDto);

        /// <summary>
        /// Función que se encarga de eliminar un registro de la tabla ModeloSancionBeneficioEconomicoDetalle.
        /// </summary>
        /// <param name="modeloSancionBeneficioEconomicoId">Identificador de la tabla ModeloSancionBeneficioEconomico.</param>
        /// <param name="beneficioEconomicoTipoId">Identificador de la tabla BeneficioEconomicoTipo.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        void Delete(int modeloSancionBeneficioEconomicoId, byte beneficioEconomicoTipoId);
    }
}