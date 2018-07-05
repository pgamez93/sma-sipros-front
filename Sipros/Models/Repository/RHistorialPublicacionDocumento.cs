using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IHistorialPublicacionDocumento.
    /// </summary>
    public class RHistorialPublicacionDocumento : IHistorialPublicacionDocumento
    {
        #region Propiedades
        private HistorialPublicacionDocumentoDal historialPublicacionDocumentoDal = new HistorialPublicacionDocumentoDal();
        #endregion

        #region Métodos
        public HistorialPublicacionDocumentoDto Add(HistorialPublicacionDocumentoDto historialPublicacionDocumentoDto)
        {
            try
            {
                return historialPublicacionDocumentoDal.Add(historialPublicacionDocumentoDto);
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