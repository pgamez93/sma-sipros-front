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
    /// Clase que implementa los métodos de la interface IProcesoSancionBitacora.
    /// </summary>
    public class RProcesoSancionBitacora : IProcesoSancionBitacora
    {
        #region Propiedades
        private ProcesoSancionBitacoraDal procesoSancionBitacoraDal = new ProcesoSancionBitacoraDal();
        #endregion

        #region Métodos
        public ProcesoSancionBitacoraDto Add(ProcesoSancionBitacoraDto procesoSancionBitacoraDto)
        {
            try
            {
                return procesoSancionBitacoraDal.Add(procesoSancionBitacoraDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<ProcesoSancionBitacoraDto> FetchAllByHito(int id)
        {
            try
            {
                return procesoSancionBitacoraDal.FetchAllByHito(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ProcesoSancionBitacoraDto Get(int procesoSancionId, string titulo)
        {
            try
            {
                return procesoSancionBitacoraDal.Get(procesoSancionId,titulo);
            }catch(Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public void update(ProcesoSancionBitacoraDto procesoSancionBitacoraDto)
        {
            try
            {
                procesoSancionBitacoraDal.update(procesoSancionBitacoraDto);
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