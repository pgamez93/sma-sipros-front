using System;
using DataAccessLayer;
using AutenticacionSma;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IModeloSancionProgramaCumplimiento.
    /// </summary>
    public class RModeloSancionProgramaCumplimiento : IModeloSancionProgramaCumplimiento
    {
        #region Propiedades
        private ModeloSancionProgramaCumplimientoDal modeloSancionProgramaCumplimientoDal = new ModeloSancionProgramaCumplimientoDal();
        #endregion

        #region Métodos
        public Boolean ExistsByModeloSancionHechoId(int id)
        {
            try
            {
                return modeloSancionProgramaCumplimientoDal.ExistsByModeloSancionHechoId(id);
            }
            catch (Exception)
            {
                throw;
            }
        }
        
        public ModeloSancionProgramaCumplimientoDto GetByModeloSancionHechoId(int id)
        {
            try
            {
                return modeloSancionProgramaCumplimientoDal.GetByModeloSancionHechoId(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ModeloSancionProgramaCumplimientoDto Add(ModeloSancionProgramaCumplimientoDto modeloSancionProgramaCumplimientoDto)
        {
            try
            {
                return modeloSancionProgramaCumplimientoDal.Add(modeloSancionProgramaCumplimientoDto);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ModeloSancionProgramaCumplimientoDto Update(ModeloSancionProgramaCumplimientoDto modeloSancionProgramaCumplimientoDto)
        {
            try
            {
                return modeloSancionProgramaCumplimientoDal.Update(modeloSancionProgramaCumplimientoDto);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void Delete(int modeloSancionHechoId)
        {
            try
            {
                if (ExistsByModeloSancionHechoId(modeloSancionHechoId))
                {
                    var modeloSancionBeneficioEconomico = GetByModeloSancionHechoId(modeloSancionHechoId);
                    modeloSancionBeneficioEconomico.FechaRegistro = DateTime.Now;
                    modeloSancionBeneficioEconomico.EstadoRegistro = false;
                    modeloSancionBeneficioEconomico.UsuarioId = SmaSeguridad.UserId;
                    Update(modeloSancionBeneficioEconomico);
                }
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