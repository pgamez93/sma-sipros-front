using System;
using System.Linq;
using DataAccessObject;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using System.Collections.Generic;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla ProcesoSancionBitacora.
    /// </summary>
    public class ProcesoSancionBitacoraDal
    {
        #region Métodos
        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionBitacora.
        /// </summary>
        /// <param name="procesoSancionBitacoraDto">Objeto ProcesoSancionBitacoraDto.</param>
        /// <returns></returns>
        public ProcesoSancionBitacoraDto Add(ProcesoSancionBitacoraDto procesoSancionBitacoraDto)
        {
            try
            {
                var procesoSancionBitacora = procesoSancionBitacoraDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ProcesoSancionBitacora.Add(procesoSancionBitacora);
                    ctx.SaveChanges();
                }
                return procesoSancionBitacora.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna una bitácora de hitos asociados a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="id">Identificador del proceso sancionatorio.</param>
        /// <returns></returns>
        public IList<ProcesoSancionBitacoraDto> FetchAllByHito(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionBitacora.Where(b => b.ProcesoSancionId == id && b.Hito && b.EstadoRegistroId).ToDTOs();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna una bitácora de hitos asociados a un proceso sancionatorio determinado.
        /// </summary>
        /// <returns></returns>
        public IList<ProcesoSancionBitacoraDto> FetchAllByHito()
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionBitacora.Where(b => b.Hito && b.EstadoRegistroId).ToDTOs();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Obtiene un proceso sancion bitacora segun el id de proceso sancion, titulo, hito= true, estadoRegistro true
        /// </summary>
        /// <param name="procesoSancionId">Id proceso sancion </param>
        /// <param name="titulo">titulo </param>
        /// <returns></returns>
        public ProcesoSancionBitacoraDto Get(int procesoSancionId, String titulo)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionBitacora.SingleOrDefault(
                           b =>
                               b.ProcesoSancionId == procesoSancionId &&
                               b.Titulo.Contains(titulo) &&
                               b.Hito == true && 
                               b.EstadoRegistroId == true).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }


        public void update(ProcesoSancionBitacoraDto procesoSancionBitacoraDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(procesoSancionBitacoraDto.ToEntity()).State = System.Data.Entity.EntityState.Modified;
                    ctx.SaveChanges();
                    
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