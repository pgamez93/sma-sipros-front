using DataTransferObject.Model;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a la vistas que se eliminarán al generarse los webservices de los otros sistemas.
    /// </summary>
    interface IEliminar
    {
        /// <summary>
        /// Función que retorna un registro de la tabla Denuncia.
        /// </summary>
        /// <param name="id">Identificador de la tabla Denuncia.</param>
        /// <returns></returns>
        Antecedente GetDenunciaById(int id);

        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoFiscalizacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoFiscalizacion.</param>
        /// <returns></returns>
        Antecedente GetProcesoFiscalizacionById(int id);

        /// <summary>
        /// Función que retorna un registro de la tabla MedidaProvisional.
        /// </summary>
        /// <param name="id">Identificador de la tabla MedidaProvisional.</param>
        /// <returns></returns>
        Antecedente GetMedidaProvisionalById(int id);
    }
}