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
    /// Clase que implementa los métodos de la interface IModeloSancionBeneficioEconomicoDetalle.
    /// </summary>
    public class RModeloSancionBeneficioEconomicoDetalle : IModeloSancionBeneficioEconomicoDetalle
    {
        #region Propiedades
        private ModeloSancionBeneficioEconomicoDetalleDal modeloSancionBeneficioEconomicoDetalleDal = new ModeloSancionBeneficioEconomicoDetalleDal();
        #endregion

        #region Métodos
        public Boolean Exists(int modeloSancionBeneficioEconomicoId, byte beneficioEconomicoTipoId)
        {
            try
            {
                return modeloSancionBeneficioEconomicoDetalleDal.Exists(modeloSancionBeneficioEconomicoId, beneficioEconomicoTipoId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ModeloSancionBeneficioEconomicoDetalleDto Get(int modeloSancionBeneficioEconomicoId, byte beneficioEconomicoTipoId)
        {
            try
            {
                return modeloSancionBeneficioEconomicoDetalleDal.Get(modeloSancionBeneficioEconomicoId, beneficioEconomicoTipoId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ModeloSancionBeneficioEconomicoDetalleDto Add(ModeloSancionBeneficioEconomicoDetalleDto modeloSancionBeneficioEconomicoDetalleDto)
        {
            try
            {
                return modeloSancionBeneficioEconomicoDetalleDal.Add(modeloSancionBeneficioEconomicoDetalleDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ModeloSancionBeneficioEconomicoDetalleDto Update(ModeloSancionBeneficioEconomicoDetalleDto modeloSancionBeneficioEconomicoDetalleDto)
        {
            try
            {
                return modeloSancionBeneficioEconomicoDetalleDal.Update(modeloSancionBeneficioEconomicoDetalleDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public void Delete(int modeloSancionBeneficioEconomicoId, byte beneficioEconomicoTipoId)
        {
            try
            {
                if (Exists(modeloSancionBeneficioEconomicoId, beneficioEconomicoTipoId)) // Existe el registro.
                {
                    var modeloSancionBeneficioEconomicoDetalle = Get(modeloSancionBeneficioEconomicoId, beneficioEconomicoTipoId); // Se obtiene un registro de la tabla ModeloSancionBeneficioEconomicoDetalle.
                    modeloSancionBeneficioEconomicoDetalle.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                    modeloSancionBeneficioEconomicoDetalle.EstadoRegistroId = false; // Se asocia el flag de registro inactivo.
                    modeloSancionBeneficioEconomicoDetalle.UsuarioId = SmaSeguridad.UserId; // Se asocia el identificador del usuario que realizó la acción.
                    Update(modeloSancionBeneficioEconomicoDetalle); // Se actualiza un registro de la tabla ModeloSancionBeneficioEconomicoDetalle.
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