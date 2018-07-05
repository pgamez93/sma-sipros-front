using System;
using System.Linq;
using DataAccessObject;
using System.Data.Entity;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla PreInstruccionPropuestaAntecedente.
    /// </summary>
    public class PreInstruccionPropuestaAntecedenteDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionPropuestaAntecedente.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionPropuestaAntecedente.</param>
        /// <returns></returns>
        public PreInstruccionPropuestaAntecedenteDto GetById(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionPropuestaAntecedente.SingleOrDefault(r => r.PreInstruccionPropuestaAntecedenteId == id && r.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionPropuestaAntecedente.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionPropuesta.</param>
        /// <returns></returns>
        public PreInstruccionPropuestaAntecedenteDto GetByPreInstruccionPropuestaId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.PreInstruccionPropuestaAntecedente.SingleOrDefault(r => r.PreInstruccionPropuestaId == id && r.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionPropuestaAntecedente.
        /// </summary>
        /// <param name="preInstruccionPropuestaAntecedenteDto">Objeto PreInstruccionPropuestaAntecedenteDto.</param>
        /// <returns></returns>
        public PreInstruccionPropuestaAntecedenteDto Add(PreInstruccionPropuestaAntecedenteDto preInstruccionPropuestaAntecedenteDto)
        {
            try
            {
                var preInstruccionPropuestaAntecedente = preInstruccionPropuestaAntecedenteDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.PreInstruccionPropuestaAntecedente.Add(preInstruccionPropuestaAntecedente);
                    ctx.SaveChanges();
                }
                return preInstruccionPropuestaAntecedente.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla PreInstruccionPropuestaAntecedente.
        /// </summary>
        /// <param name="preInstruccionPropuestaAntecedenteDto">Objeto PreInstruccionPropuestaAntecedenteDto.</param>
        /// <returns></returns>
        public PreInstruccionPropuestaAntecedenteDto Update(PreInstruccionPropuestaAntecedenteDto preInstruccionPropuestaAntecedenteDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(preInstruccionPropuestaAntecedenteDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return preInstruccionPropuestaAntecedenteDto;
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