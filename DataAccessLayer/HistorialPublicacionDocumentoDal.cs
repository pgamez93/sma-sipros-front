using System;
using DataAccessObject;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla HistorialPublicacionDocumento.
    /// </summary>
    public class HistorialPublicacionDocumentoDal
    {
        #region Métodos
        /// <summary>
        /// Función que permite agregar un registro en la tabla HistorialPublicacionDocumento.
        /// </summary>
        /// <param name="historialPublicacionDocumentoDto">Objeto HistorialPublicacionDocumentoDto.</param>
        /// <returns></returns>
        public HistorialPublicacionDocumentoDto Add(HistorialPublicacionDocumentoDto historialPublicacionDocumentoDto)
        {
            try
            {
                var historialPublicacionDocumento = historialPublicacionDocumentoDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.HistorialPublicacionDocumento.Add(historialPublicacionDocumento);
                    ctx.SaveChanges();
                }
                return historialPublicacionDocumento.ToDTO();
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