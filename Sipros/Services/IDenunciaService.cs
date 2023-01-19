using System;
using System.Threading.Tasks;
using Sipros.Models.ApiRest.Siden;

namespace Sipros.Services
{
    /// <summary>
    /// Interfaz que contiene las funciones de las denuncias.
    /// </summary>
    public interface IDenunciaService
    {
        /// <summary>
        /// Función que se encarga de archivar una denuncia determinada.
        /// </summary>
        /// <param name="denunciaId">Identificador de la denuncia.</param>
        /// <param name="tipoArchivoId">Identificador del tipo de archivo.</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción.</param>
        /// <returns></returns>
        Task<Boolean> ArchivarDenuncia(int denunciaId, int tipoArchivoId, int usuarioId);

        /// <summary>
        /// Función que se encarga agregar un nuevo documento en una denuncia determinada
        /// </summary>
        /// <param name="denunciaId">Identificador de la denuncia</param>
        /// <param name="denunciaDocumento">Objeto que contiene la información del documento de la denuncia</param>
        /// <returns></returns>
        Task<bool> AgregarDocumento(int denunciaId, dynamic denunciaDocumento);

        /// <summary>
        /// Función que retorna información de un documento de una denuncia determinada
        /// </summary>
        /// <param name="documentoId">Identificador del documento</param>
        /// <returns></returns>
        Task<DocumentoDescarga> GetDocumentoByDocumentoId(int documentoId);
    }
}