using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IHistorialDescargaDocumento.
    /// </summary>
    public class RHistorialDescargaDocumento : IHistorialDescargaDocumento
    {
        #region Propiedades
        private HistorialDescargaDocumentoDal historialDescargaDocumentoDal = new HistorialDescargaDocumentoDal();
        #endregion

        #region Métodos
        public void Add(HistorialDescargaDocumentoDto historialDescargaDocumentoDto, byte destinoId)
        {
            try
            {
                historialDescargaDocumentoDal.Add(historialDescargaDocumentoDto, destinoId);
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