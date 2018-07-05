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
    /// Clase que implementa los métodos de la interface IPreInstruccionHechoMateriaReceptor.
    /// </summary>
    public class RPreInstruccionHechoMateriaReceptor : IPreInstruccionHechoMateriaReceptor
    {
        #region Propiedades
        private PreInstruccionHechoMateriaReceptorDal preInstruccionHechoMateriaReceptorDal = new PreInstruccionHechoMateriaReceptorDal();
        #endregion

        #region Métodos
        public Boolean Exists(int preInstruccionHechoId, byte cuerpoReceptorId)
        {
            try
            {
                return preInstruccionHechoMateriaReceptorDal.Exists(preInstruccionHechoId, cuerpoReceptorId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public PreInstruccionHechoMateriaReceptorDto Add(PreInstruccionHechoMateriaReceptorDto preInstruccionHechoMateriaReceptorDto)
        {
            try
            {
                return preInstruccionHechoMateriaReceptorDal.Add(preInstruccionHechoMateriaReceptorDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public void Delete(int preInstruccionHechoId, IEnumerable<byte> cuerpoReceptorId, int usuarioId)
        {
            try
            {
                preInstruccionHechoMateriaReceptorDal.Delete(preInstruccionHechoId, cuerpoReceptorId, usuarioId);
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