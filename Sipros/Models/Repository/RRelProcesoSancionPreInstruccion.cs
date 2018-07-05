using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IRelProcesoSancionPreInstruccion.
    /// </summary>
    public class RRelProcesoSancionPreInstruccion : IRelProcesoSancionPreInstruccion
    {
        #region Propiedades
        private RelProcesoSancionPreInstruccionDal relProcesoSancionPreInstruccionDal = new RelProcesoSancionPreInstruccionDal();
        #endregion

        #region Métodos
        public Boolean Exists(int procesoSancionId, int preInstruccionId)
        {
            try
            {
                return relProcesoSancionPreInstruccionDal.Exists(procesoSancionId, preInstruccionId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public Int32 GetPreInstruccionId(int procesoSancionId)
        {
            try
            {
                return relProcesoSancionPreInstruccionDal.GetPreInstruccionId(procesoSancionId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public RelProcesoSancionPreInstruccionDto Add(RelProcesoSancionPreInstruccionDto relProcesoSancionPreInstruccionDto)
        {
            try
            {
                return relProcesoSancionPreInstruccionDal.Add(relProcesoSancionPreInstruccionDto);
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