using System;
using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ModeloSancionBeneficioEconomico.
    /// </summary>
    interface IModeloSancionBeneficioEconomico
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla ModeloSancionBeneficioEconomico.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionHecho.</param>
        /// <returns></returns>
        Boolean ExistsByModeloSancionHechoId(int id);

        /// <summary>
        /// Función que retorna un registro de la tabla ModeloSancionBeneficioEconomico.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionHecho.</param>
        /// <returns></returns>
        ModeloSancionBeneficioEconomicoDto GetByModeloSancionHechoId(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla ModeloSancionBeneficioEconomico.
        /// </summary>
        /// <param name="modeloSancionBeneficioEconomicoDto">Objeto ModeloSancionBeneficioEconomicoDto.</param>
        /// <returns></returns>
        ModeloSancionBeneficioEconomicoDto Add(ModeloSancionBeneficioEconomicoDto modeloSancionBeneficioEconomicoDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla ModeloSancionBeneficioEconomico.
        /// </summary>
        /// <param name="modeloSancionBeneficioEconomicoDto">Objeto ModeloSancionBeneficioEconomicoDto.</param>
        /// <returns></returns>
        ModeloSancionBeneficioEconomicoDto Update(ModeloSancionBeneficioEconomicoDto modeloSancionBeneficioEconomicoDto);

        /// <summary>
        /// Método que permite eliminar un registro de la tabla ModeloSancionBeneficioEconomico.
        /// </summary>
        /// <param name="modeloSancionHechoId">Identificador de la tabla ModeloSancionHecho.</param>
        void Delete(int modeloSancionHechoId);
    }
}