using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;
using System.Collections.Generic;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IPreInstruccionReservaExpediente.
    /// </summary>
    public class RPreInstruccionReservaExpediente : IPreInstruccionReservaExpediente
    {
        #region Propiedades
        private PreInstruccionReservaExpedienteDal preInstruccionReservaExpedienteDal = new PreInstruccionReservaExpedienteDal();
        #endregion

        #region Métodos
        public Boolean ExistsByPreInstruccionId(int id)
        {
            try
            {
                return preInstruccionReservaExpedienteDal.ExistsByPreInstruccionId(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public PreInstruccionReservaExpedienteDto GetByPreInstruccionId(int id)
        {
            try
            {
                return preInstruccionReservaExpedienteDal.GetByPreInstruccionId(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public PreInstruccionReservaExpedienteDto Add(PreInstruccionReservaExpedienteDto preInstruccionReservaExpedienteDto)
        {
            try
            {
                return preInstruccionReservaExpedienteDal.Add(preInstruccionReservaExpedienteDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public PreInstruccionReservaExpedienteDto Update(PreInstruccionReservaExpedienteDto preInstruccionReservaExpedienteDto)
        {
            try
            {
                return preInstruccionReservaExpedienteDal.Update(preInstruccionReservaExpedienteDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public Int32 ObtenerProximoExpedienteDisponible(string tipoSancionId, string añoSancionatorio)
        {
            try
            {
                return preInstruccionReservaExpedienteDal.ObtenerProximoExpedienteDisponible(tipoSancionId, añoSancionatorio);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public Boolean ExisteReservaExpediente(string expediente)
        {
            try
            {
                return preInstruccionReservaExpedienteDal.ExisteReservaExpediente(expediente);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<VWS_ListadoReservaExpedienteDto> ListadoReservaExpediente()
        {
            try
            {
                return preInstruccionReservaExpedienteDal.ListadoReservaExpediente();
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