using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IPreInstruccionFecha.
    /// </summary>
    public class RPreInstruccionFecha : IPreInstruccionFecha
    {
        #region Propiedades
        private PreInstruccionFechaDal preInstruccionFechaDal = new PreInstruccionFechaDal();
        #endregion

        #region Métodos
        public PreInstruccionFechaDto Add(PreInstruccionFechaDto preInstruccionFechaDto)
        {
            try
            {
                return preInstruccionFechaDal.Add(preInstruccionFechaDto);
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