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
    /// Clase que implementa los métodos de la interface IModeloSancionComponenteAfectacionCircunstancia.
    /// </summary>
    public class RModeloSancionComponenteAfectacionCircunstancia : IModeloSancionComponenteAfectacionCircunstancia
    {
        #region Propiedades
        private ModeloSancionComponenteAfectacionCircunstanciaDal modeloSancionComponenteAfectacionCircunstanciaDal = new ModeloSancionComponenteAfectacionCircunstanciaDal();
        #endregion

        #region Métodos
        public Boolean Exists(int modeloSancionComponenteAfectacionId, byte circunstanciaValorSeriedadId)
        {
            try
            {
                return modeloSancionComponenteAfectacionCircunstanciaDal.Exists(modeloSancionComponenteAfectacionId, circunstanciaValorSeriedadId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ModeloSancionComponenteAfectacionCircunstanciaDto Add(ModeloSancionComponenteAfectacionCircunstanciaDto modeloSancionComponenteAfectacionCircunstanciaDto)
        {
            try
            {
                return modeloSancionComponenteAfectacionCircunstanciaDal.Add(modeloSancionComponenteAfectacionCircunstanciaDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public void Delete(int modeloSancionComponenteAfectacionId, IEnumerable<byte> circunstanciaValorSeriedadId, int usuarioId)
        {
            try
            {
                modeloSancionComponenteAfectacionCircunstanciaDal.Delete(modeloSancionComponenteAfectacionId, circunstanciaValorSeriedadId, usuarioId);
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