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
    /// Clase que implementa los métodos de la interface IRequerimientoInformacionDestinatario.
    /// </summary>
    public class RRequerimientoInformacionDestinatario : IRequerimientoInformacionDestinatario
    {
        #region Propiedades
        private RequerimientoInformacionDestinatarioDal requerimientoInformacionDestinatarioDal = new RequerimientoInformacionDestinatarioDal();
        #endregion

        #region Métodos
        public RequerimientoInformacionDestinatarioDto GetById(int id)
        {
            try
            {
                return requerimientoInformacionDestinatarioDal.GetById(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public IList<RequerimientoInformacionDestinatarioDto> FetchAll()
        {
            try
            {
                return requerimientoInformacionDestinatarioDal.FetchAll();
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