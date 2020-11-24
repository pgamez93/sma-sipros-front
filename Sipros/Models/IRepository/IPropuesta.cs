using DataTransferObject.Dto;
using DataTransferObject.Model;
using System.Collections.Generic;
using System.Threading.Tasks;
using Sipros.Models.Xml;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla Propuesta.
    /// </summary>
    interface IPropuesta
    {

        /// <summary>
        /// Función que retorna un registro de la tabla Propuesta.
        /// </summary>
        /// <param name="id">Identificador de la tabla Propuesta.</param>
        /// <returns></returns>
        PropuestaDto GetById(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla Propuesta.
        /// </summary>
        /// <param name="propuestaDto">Objeto PropuestaDto.</param>
        /// <returns></returns>
        PropuestaDto Add(PropuestaDto propuestaDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla Propuesta.
        /// </summary>
        /// <param name="propuestaDto">Objeto PropuestaDto.</param>
        /// <returns></returns>
        PropuestaDto Update(PropuestaDto propuestaDto);

        /// <summary>
        /// Función que retorna un listado de propuestas.
        /// </summary>
        /// <returns></returns>
        IList<Propuesta> ObtenerPropuestas(int antecedenteTipoId = 0, int antecedenteId = 0);

        /// <summary>
        /// Función que retorna un listado de propuestas pendientes.
        /// </summary>
        /// <returns></returns>
        IList<Propuesta> ObtenerPropuestasPendientes(int antecedenteTipoId = 0, int antecedenteId = 0, bool incluirResolucion = true);

        /// <summary>
        /// Función que retorna un resumen de una propuesta determinada.
        /// </summary>
        /// <param name="id">Identificador de la tabla Propuesta.</param>
        /// <returns></returns>
        Propuesta Resumen(int id);

        /// <summary>
        /// Función que retorna un numero de memorandum para ser utilizado en una propuesta.
        /// </summary>
        /// <param name="anio"></param>
        /// <returns></returns>
        Task<int> ObtenerNumeroMemorandum(int anio);

        /// <summary>
        /// Función que suma un numero de memorandum para ser utilizado en una nueva propuesta.
        /// </summary>
        /// <param name="anio"></param>
        /// <param name="procesoId"></param>
        /// <param name="memorandumOrigenId"></param>
        /// <param name="usuarioId"></param>
        /// <returns></returns>
        Task<int> SumarNumeroMemorandum(int numeroMemorandum,int anio, int procesoId, int memorandumOrigenId, int usuarioId);

        /// <summary>
        /// Funcion que permite enviar la propuesta aprobada al servicio que genera los documentos
        /// </summary>
        /// <param name="propuesta"></param>
        /// <param name="encabezado"></param>
        /// <param name="parrafos"></param>
        /// <param name="numeroMemorandum"></param>
        /// <param name="usuarioId"></param>
        /// <returns></returns>
        Task<bool> EnviarPropuesta(Propuesta propuesta, EncabezadoMemorandum encabezado, IList<ParrafoMemorandum> parrafos, int numeroMemorandum, int usuarioId);
    }
}