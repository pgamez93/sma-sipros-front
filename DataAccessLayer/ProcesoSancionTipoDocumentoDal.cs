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
    /// Clase que contiene las funciones de acceso a la tabla ProcesoSancionTipoDocumento.
    /// </summary>
    public class ProcesoSancionTipoDocumentoDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancionTipoDocumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancionTipoDocumento.</param>
        /// <returns></returns>
        public ProcesoSancionTipoDocumentoDto GetById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionTipoDocumento.SingleOrDefault(p => p.ProcesoSancionTipoDocumentoId == id).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna una lista de los tipos de documentos de un proceso sancionatorio.
        /// </summary>
        /// <returns></returns>
        public IList<ProcesoSancionTipoDocumentoDto> FetchAll()
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionTipoDocumento.Where(e => e.EstadoRegistroId).OrderBy(e => e.GlosaTipoDocumento).ToList().ToDTOs();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna una lista filtrada de tipos de documentos de un proceso sancionatorio.
        /// </summary>
        /// <param name="tipoDocumentoId">Listado que contiene los identificadores de los tipos de documento.</param>
        /// <returns></returns>
        public IList<ProcesoSancionTipoDocumentoDto> FetchAll(IEnumerable<Byte> tipoDocumentoId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return
                        ctx.ProcesoSancionTipoDocumento.Where(
                            t => tipoDocumentoId.Contains(t.ProcesoSancionTipoDocumentoId) && t.EstadoRegistroId)
                            .OrderBy(t => t.GlosaTipoDocumento).ToList().ToDTOs();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }
        #endregion
    }
}