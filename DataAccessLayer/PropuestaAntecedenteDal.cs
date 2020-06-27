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
    /// Clase que contiene las funciones de acceso a la tabla PropuestaAntecedente.
    /// </summary>
    public class PropuestaAntecedenteDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla PropuestaAntecedente.
        /// </summary>
        /// <param name="id">Identificador de la tabla Propuesta.</param>
        /// <returns></returns>
        public PropuestaAntecedenteDto GetByPropuestaId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PropuestaAntecedente.SingleOrDefault(p => p.PropuestaId == id && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla PropuestaAntecedente.
        /// </summary>
        /// <param name="propuestaAntecedenteDto">Objeto PropuestaAntecedenteDto.</param>
        /// <returns></returns>
        public PropuestaAntecedenteDto Add(PropuestaAntecedenteDto propuestaAntecedenteDto)
        {
            try
            {
                var propuestaAntecedente = propuestaAntecedenteDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.PropuestaAntecedente.Add(propuestaAntecedente);
                    ctx.SaveChanges();
                }
                return propuestaAntecedente.ToDTO();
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