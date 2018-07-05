using System;
using System.Linq;
using DataAccessObject;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using System.Collections.Generic;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla PreInstruccionTipoDocumento.
    /// </summary>
    public class PreInstruccionTipoDocumentoDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionTipoDocumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionTipoDocumento.</param>
        /// <returns></returns>
        public PreInstruccionTipoDocumentoDto GetById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return PreInstruccionTipoDocumentoAssembler.ToDTO(ctx.PreInstruccionTipoDocumento.SingleOrDefault(p => p.PreInstruccionTipoDocumentoId == id));
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna una lista de los documentos de una pre-instrucción.
        /// </summary>
        /// <returns></returns>
        public IList<PreInstruccionTipoDocumentoDto> FetchAll()
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return PreInstruccionTipoDocumentoAssembler.ToDTOs(ctx.PreInstruccionTipoDocumento.Where(e => e.EstadoRegistroId).OrderBy(e => e.GlosaTipoDocumento).ToList());
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        /// <summary>
        /// Función que retorna una lista de los documentos de una pre-instrucción.
        /// </summary>
        /// <param name="tipoDocumentoId">Lista que contiene identificadores de tipo de documentos.</param>
        /// <returns></returns>
        public IList<PreInstruccionTipoDocumentoDto> FetchAll(IEnumerable<byte> tipoDocumentoId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return
                        PreInstruccionTipoDocumentoAssembler.ToDTOs(
                            ctx.PreInstruccionTipoDocumento.Where(
                                e => tipoDocumentoId.Contains(e.PreInstruccionTipoDocumentoId) && e.EstadoRegistroId)
                                .OrderBy(e => e.GlosaTipoDocumento)
                                .ToList());
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }
        #endregion
    }
}