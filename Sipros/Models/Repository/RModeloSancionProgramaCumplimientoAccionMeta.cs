using System;
using DataAccessLayer;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IModeloSancionProgramaCumplimientoAccionMeta.
    /// </summary>
    public class RModeloSancionProgramaCumplimientoAccionMeta : IModeloSancionProgramaCumplimientoAccionMeta
    {
        #region Propiedades
        private ModeloSancionProgramaCumplimientoAccionMetaDal modeloSancionProgramaCumplimientoAccionMetaDal = new ModeloSancionProgramaCumplimientoAccionMetaDal();
        #endregion

        #region Métodos
        public Boolean Exists(int modeloSancionProgramaCumplimientoId, int accionMetaId)
        {
            try
            {
                return modeloSancionProgramaCumplimientoAccionMetaDal.Exists(modeloSancionProgramaCumplimientoId, accionMetaId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ModeloSancionProgramaCumplimientoAccionMetaDto Get(int modeloSancionProgramaCumplimientoId, int accionMetaId)
        {
            try
            {
                return modeloSancionProgramaCumplimientoAccionMetaDal.Get(modeloSancionProgramaCumplimientoId, accionMetaId);
            }
            catch (Exception)
            {
                throw;
            }
        }
        
        public ModeloSancionProgramaCumplimientoAccionMetaDto Add(ModeloSancionProgramaCumplimientoAccionMetaDto modeloSancionProgramaCumplimientoAccionMetaDto)
        {
            try
            {
                return modeloSancionProgramaCumplimientoAccionMetaDal.Add(modeloSancionProgramaCumplimientoAccionMetaDto);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ModeloSancionProgramaCumplimientoAccionMetaDto Update(ModeloSancionProgramaCumplimientoAccionMetaDto modeloSancionProgramaCumplimientoAccionMetaDto)
        {
            try
            {
                return modeloSancionProgramaCumplimientoAccionMetaDal.Update(modeloSancionProgramaCumplimientoAccionMetaDto);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}