using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IPreInstruccionPropuestaAgrupacion.
    /// </summary>
    public class RPreInstruccionPropuestaAgrupacion : IPreInstruccionPropuestaAgrupacion
    {
        #region Propiedades
        private PreInstruccionPropuestaAgrupacionDal preInstruccionPropuestaAgrupacionDal = new PreInstruccionPropuestaAgrupacionDal();
        #endregion

        #region Métodos
        public PreInstruccionPropuestaAgrupacionDto GetByPreInstruccionPropuestaId(int id)
        {
            try
            {
                return preInstruccionPropuestaAgrupacionDal.GetByPreInstruccionPropuestaId(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public PreInstruccionPropuestaAgrupacionDto Add(PreInstruccionPropuestaAgrupacionDto preInstruccionPropuestaAgrupacionDto)
        {
            try
            {
                return preInstruccionPropuestaAgrupacionDal.Add(preInstruccionPropuestaAgrupacionDto);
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