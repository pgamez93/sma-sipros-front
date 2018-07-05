using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IPreInstruccionBitacora.
    /// </summary>
    public class RPreInstruccionBitacora : IPreInstruccionBitacora
    {
        #region Propiedades
        private PreInstruccionBitacoraDal preInstruccionBitacoraDal = new PreInstruccionBitacoraDal();
        #endregion

        #region Métodos
        public PreInstruccionBitacoraDto Add(PreInstruccionBitacoraDto preInstruccionBitacoraDto)
        {
            try
            {
                return preInstruccionBitacoraDal.Add(preInstruccionBitacoraDto);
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