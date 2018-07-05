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
    /// Clase que implementa los métodos de la interface ICategoriaClasificacionInfraccion.
    /// </summary>
    public class RCategoriaClasificacionInfraccion : ICategoriaClasificacionInfraccion
    {
        #region Propiedades
        private CategoriaClasificacionInfraccionDal categoriaClasificacionInfraccionDal = new CategoriaClasificacionInfraccionDal();
        #endregion

        #region Métodos
        public IList<CategoriaClasificacionInfraccionDto> FetchAll()
        {
            try
            {
                return categoriaClasificacionInfraccionDal.FetchAll();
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