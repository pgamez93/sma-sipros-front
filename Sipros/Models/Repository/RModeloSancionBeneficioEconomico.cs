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
    /// Clase que implementa los métodos de la interface IModeloSancionBeneficioEconomico.
    /// </summary>
    public class RModeloSancionBeneficioEconomico : IModeloSancionBeneficioEconomico
    {
        #region Propiedades
        private ModeloSancionBeneficioEconomicoDal modeloSancionBeneficioEconomicoDal = new ModeloSancionBeneficioEconomicoDal();
        #endregion

        #region Métodos
        public Boolean ExistsByModeloSancionHechoId(int id)
        {
            try
            {
                return modeloSancionBeneficioEconomicoDal.ExistsByModeloSancionHechoId(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ModeloSancionBeneficioEconomicoDto GetByModeloSancionHechoId(int id)
        {
            try
            {
                return modeloSancionBeneficioEconomicoDal.GetByModeloSancionHechoId(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ModeloSancionBeneficioEconomicoDto Add(ModeloSancionBeneficioEconomicoDto modeloSancionBeneficioEconomicoDto)
        {
            try
            {
                return modeloSancionBeneficioEconomicoDal.Add(modeloSancionBeneficioEconomicoDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ModeloSancionBeneficioEconomicoDto Update(ModeloSancionBeneficioEconomicoDto modeloSancionBeneficioEconomicoDto)
        {
            try
            {
                return modeloSancionBeneficioEconomicoDal.Update(modeloSancionBeneficioEconomicoDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public void Delete(int modeloSancionHechoId)
        {
            try
            {
                if (ExistsByModeloSancionHechoId(modeloSancionHechoId)) // Existe el registro.
                {
                    var modeloSancionBeneficioEconomico = GetByModeloSancionHechoId(modeloSancionHechoId); // Se obtiene un registro de la tabla ModeloSancionBeneficioEconomico.
                    modeloSancionBeneficioEconomico.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                    modeloSancionBeneficioEconomico.EstadoRegistroId = false; // Se asocia el flag de registro inactivo.
                    modeloSancionBeneficioEconomico.UsuarioId = SmaSeguridad.UserId; // Se asocia el identificador del usuario que realizó la acción.
                    Update(modeloSancionBeneficioEconomico); // Se actualiza un registro de la tabla ModeloSancionBeneficioEconomico.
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