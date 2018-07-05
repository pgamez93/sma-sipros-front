using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IRelPropuestaPreInstruccionTipo.
    /// </summary>
    public class RRelPropuestaPreInstruccionTipo : IRelPropuestaPreInstruccionTipo
    {
        #region Propiedades
        private RelPropuestaPreInstruccionTipoDal relPropuestaPreInstruccionTipoDal = new RelPropuestaPreInstruccionTipoDal();
        #endregion

        #region Métodos
        public RelPropuestaPreInstruccionTipoDto GetByPropuestaId(int id)
        {
            try
            {
                return relPropuestaPreInstruccionTipoDal.GetByPropuestaId(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public RelPropuestaPreInstruccionTipoDto Add(RelPropuestaPreInstruccionTipoDto relPropuestaPreInstruccionTipoDto)
        {
            try
            {
                return relPropuestaPreInstruccionTipoDal.Add(relPropuestaPreInstruccionTipoDto);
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