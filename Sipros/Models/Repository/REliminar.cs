using System;
using DataAccessLayer;
using LibreriaBaseSma.Base;
using System.Diagnostics;
using DataTransferObject.Model;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IEliminar.
    /// </summary>
    public class REliminar : IEliminar
    {
        #region Propiedades
        private EliminarDal eliminarDal = new EliminarDal();
        #endregion

        #region Métodos
        public Antecedente GetDenunciaById(int id)
        {
            try
            {
                return eliminarDal.GetDenunciaById(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public Antecedente GetProcesoFiscalizacionById(int id)
        {
            try
            {
                return eliminarDal.GetProcesoFiscalizacionById(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public Antecedente GetMedidaProvisionalById(int id)
        {
            try
            {
                return eliminarDal.GetMedidaProvisionalById(id);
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