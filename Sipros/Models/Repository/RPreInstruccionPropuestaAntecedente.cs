using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IPreInstruccionPropuestaAntecedente.
    /// </summary>
    public class RPreInstruccionPropuestaAntecedente : IPreInstruccionPropuestaAntecedente
    {
        #region Propiedades
        private PreInstruccionPropuestaAntecedenteDal preInstruccionPropuestaAntecedenteDal = new PreInstruccionPropuestaAntecedenteDal();
        #endregion

        #region Métodos
        public PreInstruccionPropuestaAntecedenteDto GetByPreInstruccionPropuestaId(int id)
        {
            try
            {
                return preInstruccionPropuestaAntecedenteDal.GetByPreInstruccionPropuestaId(id) ?? new PreInstruccionPropuestaAntecedenteDto();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public PreInstruccionPropuestaAntecedenteDto Add(PreInstruccionPropuestaAntecedenteDto preInstruccionPropuestaAntecedenteDto)
        {
            try
            {
                return preInstruccionPropuestaAntecedenteDal.Add(preInstruccionPropuestaAntecedenteDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public PreInstruccionPropuestaAntecedenteDto Update(PreInstruccionPropuestaAntecedenteDto preInstruccionPropuestaAntecedenteDto)
        {
            try
            {
                return preInstruccionPropuestaAntecedenteDal.Update(preInstruccionPropuestaAntecedenteDto);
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