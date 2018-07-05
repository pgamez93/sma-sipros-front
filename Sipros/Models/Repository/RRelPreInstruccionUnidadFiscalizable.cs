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
    /// Clase que implementa los métodos de la interface IRelPreInstruccionUnidadFiscalizable.
    /// </summary>
    public class RRelPreInstruccionUnidadFiscalizable : IRelPreInstruccionUnidadFiscalizable
    {
        #region Propiedades
        private RelPreInstruccionUnidadFiscalizableDal preInstruccionUnidadFiscalizableDal = new RelPreInstruccionUnidadFiscalizableDal();
        #endregion

        #region Métodos
        public IList<RelPreInstruccionUnidadFiscalizableDto> GetByPreInstruccionId(int id)
        {
            try
            {
                return preInstruccionUnidadFiscalizableDal.GetByPreInstruccionId(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public IList<RelPreInstruccionUnidadFiscalizableDto> GetByPreInstruccionId(IEnumerable<Int32> id)
        {
            try
            {
                return preInstruccionUnidadFiscalizableDal.GetByPreInstruccionId(id);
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