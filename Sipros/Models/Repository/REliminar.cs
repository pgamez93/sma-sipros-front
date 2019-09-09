using System;
using System.Collections.Generic;
using DataAccessLayer;
using System.Diagnostics;
using System.Linq;
using LibreriaBaseSma.Base;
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

        public IList<Antecedente> GetProcesoFiscalizacionById(IList<int> listadoId)
        {
            try
            {
                var listadoAntecedente = new List<Antecedente>();
                if (listadoId.Any())
                    foreach (var id in listadoId)
                        listadoAntecedente.Add(GetProcesoFiscalizacionById(id));
                return listadoAntecedente;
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


        public Antecedente GetReporteSeguimientoById(int id)
        {
            try
            {
                return eliminarDal.GetReporteSeguimientoById(id);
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