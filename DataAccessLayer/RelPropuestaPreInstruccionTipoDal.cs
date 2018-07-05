using System;
using System.Linq;
using DataAccessObject;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla RelPropuestaPreInstruccionTipo.
    /// </summary>
    public class RelPropuestaPreInstruccionTipoDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla RelPropuestaPreInstruccionTipo.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionPropuesta.</param>
        /// <returns></returns>
        public RelPropuestaPreInstruccionTipoDto GetByPropuestaId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return RelPropuestaPreInstruccionTipoAssembler.ToDTO(ctx.RelPropuestaPreInstruccionTipo.SingleOrDefault(p => p.PreInstruccionPropuestaId == id && p.EstadoRegistroId));
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla RelPropuestaPreInstruccionTipo.
        /// </summary>
        /// <param name="relPropuestaPreInstruccionTipoDto">Objeto RelPropuestaPreInstruccionTipoDto.</param>
        /// <returns></returns>
        public RelPropuestaPreInstruccionTipoDto Add(RelPropuestaPreInstruccionTipoDto relPropuestaPreInstruccionTipoDto)
        {
            try
            {
                var relPropuestaPreInstruccionTipo = RelPropuestaPreInstruccionTipoAssembler.ToEntity(relPropuestaPreInstruccionTipoDto);
                using (var ctx = new SiprosEntities())
                {
                    ctx.RelPropuestaPreInstruccionTipo.Add(relPropuestaPreInstruccionTipo);
                    ctx.SaveChanges();
                }
                return RelPropuestaPreInstruccionTipoAssembler.ToDTO(relPropuestaPreInstruccionTipo);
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