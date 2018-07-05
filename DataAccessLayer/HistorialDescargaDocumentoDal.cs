using System;
using DataAccessObject;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla HistorialDescargaDocumento.
    /// </summary>
    public class HistorialDescargaDocumentoDal
    {
        #region Métodos
        /// <summary>
        /// Función que permite agregar un registro en la tabla HistorialDescargaDocumento.
        /// </summary>
        /// <param name="historialDescargaDocumentoDto">Objeto HistorialDescargaDocumentoDto.</param>
        /// <param name="destinoId">Identificador de la tabla de destino.</param>
        /// <returns></returns>
        public void Add(HistorialDescargaDocumentoDto historialDescargaDocumentoDto, byte destinoId)
        {
            try
            {
                var historialDescargaDocumento = historialDescargaDocumentoDto.ToEntity();
                if (destinoId == 1)
                {
                    using (var ctx = new SiprosEntities())
                    {
                        ctx.HistorialDescargaDocumento.Add(historialDescargaDocumento);
                        ctx.SaveChanges();
                    }
                }
                if (destinoId == 2)
                {
                    using (var ctx = new SiprosEntities())
                    {
                        ctx.SPI_SIF_HistorialDescargaDocumento(historialDescargaDocumentoDto.ModuloTipoDocumentoId,
                            historialDescargaDocumentoDto.DocumentoId, historialDescargaDocumentoDto.UsuarioId,
                            historialDescargaDocumentoDto.DireccionIp, historialDescargaDocumentoDto.Url,
                            historialDescargaDocumentoDto.Navegador, historialDescargaDocumentoDto.NavegadorVersion,
                            historialDescargaDocumentoDto.SistemaOperativo);
                    }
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