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
    /// Clase que implementa los métodos de la interface IPreInstruccionAntecedente.
    /// </summary>
    public class RPreInstruccionAntecedente : IPreInstruccionAntecedente
    {
        #region Propiedades
        private PreInstruccionAntecedenteDal preInstruccionAntecedenteDal = new PreInstruccionAntecedenteDal();
        #endregion

        #region Métodos
        public Boolean Exists(int preInstruccionId, byte preInstruccionAntecedenteTipoId, int antecedenteId)
        {
            try
            {
                return preInstruccionAntecedenteDal.Exists(preInstruccionId, preInstruccionAntecedenteTipoId, antecedenteId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public PreInstruccionAntecedenteDto Get(int preInstruccionId, byte preInstruccionAntecedenteTipoId, int antecedenteId)
        {
            try
            {
                return preInstruccionAntecedenteDal.Get(preInstruccionId, preInstruccionAntecedenteTipoId, antecedenteId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public PreInstruccionAntecedenteDto Add(PreInstruccionAntecedenteDto preInstruccionAntecedenteDto)
        {
            try
            {
                return preInstruccionAntecedenteDal.Add(preInstruccionAntecedenteDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public PreInstruccionAntecedenteDto Update(PreInstruccionAntecedenteDto preInstruccionAntecedenteDto)
        {
            try
            {
                return preInstruccionAntecedenteDal.Update(preInstruccionAntecedenteDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IEnumerable<Int32> GetPreInstruccionIdByProcesoFiscalizacionId(int[] procesoFiscalizacionId)
        {
            try
            {
                return preInstruccionAntecedenteDal.GetPreInstruccionIdByProcesoFiscalizacionId(procesoFiscalizacionId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IEnumerable<Int32> ObtenerListadoAntecedenteId(int preInstruccionId, byte preInstruccionAntecedenteTipoId)
        {
            try
            {
                return preInstruccionAntecedenteDal.ObtenerListadoAntecedenteId(preInstruccionId, preInstruccionAntecedenteTipoId);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}