using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Model;
using Sipros.Models.IRepository;
using System.Collections.Generic;

namespace Sipros.Models.Repository
{
    public class RMedidaProvisionalFecha : IMedidaProvisionalFecha
    {
        #region Propiedades
        private MedidaProvisionalFechaDal medidaProvisionalFechaDal = new MedidaProvisionalFechaDal();
        #endregion

        #region Métodos
        public IList<DatoMedidaProvisionalFechaCalendario> FetchAllByMedidaProvisionalFechaCalendarioId(int id)
        {
            try
            {
                return medidaProvisionalFechaDal.FetchAllByMedidaProvisionalFechaCalendarioId(id);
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