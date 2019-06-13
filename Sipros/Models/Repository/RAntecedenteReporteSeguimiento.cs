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
    /// Clase que implementa los métodos de la interface IAntecedenteReporteSeguimiento.
    /// </summary>
    public class RAntecedenteReporteSeguimiento : IAntecedenteReporteSeguimiento
    {
        #region Propiedades
        private AntecedenteReporteSeguimientoDal antecedenteReporteSeguimientoDal = new AntecedenteReporteSeguimientoDal();
        #endregion

        #region Métodos
        public void Delete(int ReporteSeguimientoId, int usuarioId)
        {
            try
            {
                antecedenteReporteSeguimientoDal.Delete(ReporteSeguimientoId, usuarioId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<SPS_AntecedenteReporteSeguimiento_ResultDto> ListarReporteSeguimientoDisponible(string textoBuscador)
        {
            try
            {
                return antecedenteReporteSeguimientoDal.ListarReporteSeguimientoDisponible(textoBuscador);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        //public IList<SPS_AntecedenteReporteSeguimientoByUnidadFiscalizableId_ResultDto> ListarReporteSeguimientoByUnidadFiscalizableId(int id)
        //{
        //    try
        //    {
        //        return antecedenteReporteSeguimientoDal.ListarReporteSeguimientoByUnidadFiscalizableId(id);
        //    }
        //    catch (Exception ex)
        //    {
        //        ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
        //        throw;
        //    }
        //}
        #endregion
    }
}