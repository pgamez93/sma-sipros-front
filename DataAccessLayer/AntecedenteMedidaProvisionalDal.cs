using System;
using System.Linq;
using DataAccessObject;
using System.Diagnostics;
using System.Data.Entity;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using System.Collections.Generic;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla AntecedenteMedidaProvisional.
    /// </summary>
    public class AntecedenteMedidaProvisionalDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro activo en la tabla AntecedenteMedidaProvisional.
        /// </summary>
        /// <param name="id">Identificador de la medida provisional.</param>
        /// <returns></returns>
        public Boolean Exists(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.AntecedenteMedidaProvisional.Any(m => m.MedidaProvisionalId == id && m.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla AntecedenteMedidaProvisional.
        /// </summary>
        /// <param name="id">Identificador de la medida provisional.</param>
        /// <returns></returns>
        public AntecedenteMedidaProvisionalDto GetByMedidaProvisionalId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.AntecedenteMedidaProvisional.SingleOrDefault(m => m.MedidaProvisionalId == id && m.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla AntecedenteMedidaProvisional.
        /// </summary>
        /// <param name="antecedenteMedidaProvisionalDto">Objeto AntecedenteMedidaProvisionalDto.</param>
        /// <returns></returns>
        public AntecedenteMedidaProvisionalDto Update(AntecedenteMedidaProvisionalDto antecedenteMedidaProvisionalDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(antecedenteMedidaProvisionalDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return antecedenteMedidaProvisionalDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Método que desactiva un registro asociada a una medida provisional determinada.
        /// </summary>
        /// <param name="medidaProvisionalId">Identificador de la medida provisional.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        public void Delete(int medidaProvisionalId, int usuarioId)
        {
            try
            {
                if (Exists(medidaProvisionalId)) // Si existe el registro.
                {
                    var antecedenteMedidaProvisional = GetByMedidaProvisionalId(medidaProvisionalId); // Se obtiene un registro de la tabla AntecedenteMedidaProvisional.
                    antecedenteMedidaProvisional.EstadoRegistroId = false; // Se inhabilita el registro.
                    antecedenteMedidaProvisional.FechaRegistro = DateTime.Now; // Se registra la fecha y hora actual del sistema.
                    antecedenteMedidaProvisional.UsuarioId = usuarioId; // Se actualiza el identificador del usuario que realizó la acción.
                    Update(antecedenteMedidaProvisional); // Se actualiza un registro de la tabla AntecedenteMedidaProvisional.
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de retorna una o más medidas provisionales coincidentes a los parámetros de búsqueda del formulario.
        /// </summary>
        /// <param name="textoBuscador">Texto del buscador.</param>
        /// <returns></returns>
        public IList<SPS_AntecedenteMedidaProvisional_ResultDto> ListarMedidaProvisionalDisponible(string textoBuscador)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.SPS_AntecedenteMedidaProvisional(textoBuscador).ToList().ToDTOs();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de retorna una o más medidas provisionales asociadas a una unidad fiscalizable determinada.
        /// </summary>
        /// <param name="id">Identificador de una unidad fiscalizable.</param>
        /// <returns></returns>
        public IList<SPS_AntecedenteMedidaProvisionalByUnidadFiscalizableId_ResultDto> ListarMedidaProvisionalByUnidadFiscalizableId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.SPS_AntecedenteMedidaProvisionalByUnidadFiscalizableId(id).ToList().ToDTOs();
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