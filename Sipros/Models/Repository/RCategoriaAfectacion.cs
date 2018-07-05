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
    /// Clase que implementa los métodos de la interface ICategoriaAfectacion.
    /// </summary>
    public class RCategoriaAfectacion : ICategoriaAfectacion
    {
        #region Propiedades
        private CategoriaAfectacionDal categoriaAfectacionDal = new CategoriaAfectacionDal();
        #endregion

        #region Métodos
        public CategoriaAfectacionDto GetById(byte id)
        {
            try
            {
                return categoriaAfectacionDal.GetById(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<CategoriaAfectacionDto> FetchAll()
        {
            try
            {
                return categoriaAfectacionDal.FetchAll();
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