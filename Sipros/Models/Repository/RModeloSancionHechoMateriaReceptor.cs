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
    /// Clase que implementa los métodos de la interface IModeloSancionHechoMateriaReceptor.
    /// </summary>
    public class RModeloSancionHechoMateriaReceptor : IModeloSancionHechoMateriaReceptor
    {
        #region Propiedades
        private ModeloSancionHechoMateriaReceptorDal modeloSancionHechoMateriaReceptorDal = new ModeloSancionHechoMateriaReceptorDal();
        #endregion

        #region Métodos
        public Boolean Exists(int modeloSancionHechoId, byte cuerpoReceptorId)
        {
            try
            {
                return modeloSancionHechoMateriaReceptorDal.Exists(modeloSancionHechoId, cuerpoReceptorId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ModeloSancionHechoMateriaReceptorDto Add(ModeloSancionHechoMateriaReceptorDto modeloSancionHechoMateriaReceptorDto)
        {
            try
            {
                return modeloSancionHechoMateriaReceptorDal.Add(modeloSancionHechoMateriaReceptorDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public void Delete(int modeloSancionHechoId, IEnumerable<byte> cuerpoReceptorId, int usuarioId)
        {
            try
            {
                modeloSancionHechoMateriaReceptorDal.Delete(modeloSancionHechoId, cuerpoReceptorId, usuarioId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<ModeloSancionHechoMateriaReceptorDto> FetchAll(int modeloSancionHechoId)
        {
            try
            {
                return modeloSancionHechoMateriaReceptorDal.FetchAll(modeloSancionHechoId);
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