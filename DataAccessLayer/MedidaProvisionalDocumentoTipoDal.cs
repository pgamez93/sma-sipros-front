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
    /// Clase que contiene las funciones de acceso a la tabla MedidaProvisionalDocumentoTipo.
    /// </summary>
    public class MedidaProvisionalDocumentoTipoDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna una lista filtrada de tipos de documentos de una medida provisional.
        /// </summary>
        /// <param name="tipoDocumentoId">Listado que contiene los identificadores de los tipos de documento.</param>
        /// <returns></returns>
        public IList<MedidaProvisionalDocumentoTipoDto> FetchAll(IEnumerable<Byte> tipoDocumentoId)
        {
            try
            {
                using (var ctx = new SifEntities())
                {
                    return ctx.MedidaProvisionalDocumentoTipo.Where(e => e.EstadoRegistroId && tipoDocumentoId.Contains(e.MedidaProvisionalDocumentoTipoId)).OrderBy(e => e.GlosaDocumentoTipo).ToList().ToDTOs();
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