using System;
using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla RelPreInstruccionPersona.
    /// </summary>
    interface IRelPreInstruccionPersona
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla RelPreInstruccionPersona.
        /// </summary>
        /// <param name="preInstruccionid">Identificador de la tabla PreInstruccion.</param>
        /// <param name="personaId">Identificador de la tabla Persona.</param>
        /// <returns></returns>
        Boolean Exists(int preInstruccionid, int personaId);

        /// <summary>
        /// Función que permite agregar un registro en la tabla RelPreInstruccionPersona.
        /// </summary>
        /// <param name="relPreInstruccionPersonaDto">Objeto RelPreInstruccionPersonaDto.</param>
        /// <returns></returns>
        RelPreInstruccionPersonaDto Add(RelPreInstruccionPersonaDto relPreInstruccionPersonaDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla RelPreInstruccionPersona.
        /// </summary>
        /// <param name="relPreInstruccionPersonaDto">Objeto RelPreInstruccionPersonaDto.</param>
        /// <returns></returns>
        RelPreInstruccionPersonaDto Update(RelPreInstruccionPersonaDto relPreInstruccionPersonaDto);

        /// <summary>
        /// Método que se encarga de desactivar los registros de una pre-instrucción y un listado de personas.
        /// </summary>
        /// <param name="preInstruccionid">Identificador de la pre-instrucción.</param>
        /// <param name="personaId">Listado de personas que no se eliminaran.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        void Delete(int preInstruccionid, IEnumerable<int> personaId, int usuarioId);
    }
}