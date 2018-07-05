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
    /// Clase que implementa los métodos de la interface IPreInstruccionAgrupacion.
    /// </summary>
    public class RPreInstruccionAgrupacion : IPreInstruccionAgrupacion
    {
        #region Propiedades
        private PreInstruccionAgrupacionDal preInstruccionAgrupacionDal = new PreInstruccionAgrupacionDal();
        #endregion

        #region Métodos
        public Boolean Exists(int id)
        {
            try
            {
                return preInstruccionAgrupacionDal.Exists(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return false;
            }
        }

        public Boolean ExistsByPreInstruccionId(int id)
        {
            try
            {
                return preInstruccionAgrupacionDal.ExistsByPreInstruccionId(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return false;
            }
        }

        public PreInstruccionAgrupacionDto GetByPreInstruccionId(int id)
        {
            try
            {
                return preInstruccionAgrupacionDal.GetByPreInstruccionId(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public PreInstruccionAgrupacionDto Add(PreInstruccionAgrupacionDto preInstruccionAgrupacionDto)
        {
            try
            {
                return preInstruccionAgrupacionDal.Add(preInstruccionAgrupacionDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public PreInstruccionAgrupacionDto Update(PreInstruccionAgrupacionDto preInstruccionAgrupacionDto)
        {
            try
            {
                return preInstruccionAgrupacionDal.Update(preInstruccionAgrupacionDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public IList<PreInstruccionDto> FetchAllById(int id)
        {
            try
            {
                return preInstruccionAgrupacionDal.FetchAllById(id);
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