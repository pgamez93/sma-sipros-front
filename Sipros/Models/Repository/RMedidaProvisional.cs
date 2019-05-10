using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Model;
using Sipros.Models.IRepository;
using System.Collections.Generic;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IMedidaProvisional.
    /// </summary>
    public class RMedidaProvisional : IMedidaProvisional
    {
        #region Propiedades
        private MedidaProvisionalDal medidaProvisionalDal = new MedidaProvisionalDal();
        #endregion

        #region Métodos
        public Boolean Exists(int id)
        {
            try
            {
                return medidaProvisionalDal.Exists(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public MedidaProvisionalDto GetById(int id)
        {
            try
            {
                return medidaProvisionalDal.GetById(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public DatoMedidaProvisional ResumenCompleto(int id)
        {
            try
            {
                return medidaProvisionalDal.ResumenCompleto(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<DatoMedidaProvisional> BuscarMedidaProvisional(string nombre, int[] listadoRegion, int[] listadoComuna, string expediente, string expedienteProcesoSancion)
        {
            try
            {
                return medidaProvisionalDal.BuscarMedidaProvisional(nombre, (listadoRegion != null) ? string.Join(",", listadoRegion) : null, (listadoComuna != null) ? string.Join(",", listadoComuna) : null, expediente, expedienteProcesoSancion);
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