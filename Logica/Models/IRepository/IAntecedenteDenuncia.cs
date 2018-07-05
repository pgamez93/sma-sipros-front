using System;
using DataTransferObject.General;

namespace Logica.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla AntecedenteDenuncia.
    /// </summary>
    interface IAntecedenteDenuncia
    {
        /// <summary>
        /// Función que se encarga de validar si existe una denuncia derivada como antecedente de una pre-instrucción.
        /// </summary>
        /// <param name="id">Identificador de la denuncia.</param>
        /// <returns></returns>
        Boolean ValidarExistenciaDenuncia(int id);

        /// <summary>
        /// Función que permite ingresar denuncias asociadas a una propuesta al saco de antecedentes.
        /// </summary>
        /// <param name="denunciaPropuestaId">Identificador de la propuesta.</param>
        /// <returns></returns>
        Proceso RegistrarAntecedenteDenuncia(int denunciaPropuestaId);
    }
}