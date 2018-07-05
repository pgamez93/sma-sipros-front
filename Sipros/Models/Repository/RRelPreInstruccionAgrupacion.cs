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
    /// Clase que implementa los métodos de la interface IRelPreInstruccionAgrupacion.
    /// </summary>
    public class RRelPreInstruccionAgrupacion : IRelPreInstruccionAgrupacion
    {
        #region Propiedades
        private RelPreInstruccionAgrupacionDal relPreInstruccionAgrupacionDal = new RelPreInstruccionAgrupacionDal();
        #endregion

        #region Métodos
        public Boolean Exists(int preInstruccionId)
        {
            try
            {
                return relPreInstruccionAgrupacionDal.Exists(preInstruccionId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public RelPreInstruccionAgrupacionDto Add(RelPreInstruccionAgrupacionDto relPreInstruccionAgrupacionDto)
        {
            try
            {
                return relPreInstruccionAgrupacionDal.Add(relPreInstruccionAgrupacionDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public RelPreInstruccionAgrupacionDto Update(RelPreInstruccionAgrupacionDto relPreInstruccionAgrupacionDto)
        {
            try
            {
                return relPreInstruccionAgrupacionDal.Update(relPreInstruccionAgrupacionDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public IList<RelPreInstruccionAgrupacionDto> FetchAllByPreInstruccionAgrupacionId(int id)
        {
            try
            {
                return relPreInstruccionAgrupacionDal.FetchAllByPreInstruccionAgrupacionId(id);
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