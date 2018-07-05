using System;
using System.Linq;
using DataAccessObject;
using System.Data.Entity;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using System.Collections.Generic;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla ProcesoSancionInstrumento.
    /// </summary>
    public class ProcesoSancionInstrumentoDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla ProcesoSancionInstrumento.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="instrumentoSmaId">Identificador del instrumento.</param>
        /// <returns></returns>
        public Boolean Exists(int procesoSancionId, int instrumentoSmaId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionInstrumento.Any(i => i.ProcesoSancionId == procesoSancionId && i.InstrumentoSmaId == instrumentoSmaId && i.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancionInstrumento.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="instrumentoSmaId">Identificador del instrumento.</param>
        /// <returns></returns>
        public ProcesoSancionInstrumentoDto Get(int procesoSancionId, int instrumentoSmaId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionInstrumento.SingleOrDefault(i => i.ProcesoSancionId == procesoSancionId && i.InstrumentoSmaId == instrumentoSmaId && i.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionInstrumento.
        /// </summary>
        /// <param name="procesoSancionInstrumentoDto">Objeto ProcesoSancionInstrumentoDto.</param>
        /// <returns></returns>
        public ProcesoSancionInstrumentoDto Add(ProcesoSancionInstrumentoDto procesoSancionInstrumentoDto)
        {
            try
            {
                var procesoSancionInstrumento = procesoSancionInstrumentoDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ProcesoSancionInstrumento.Add(procesoSancionInstrumento);
                    ctx.SaveChanges();
                }
                return procesoSancionInstrumento.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla ProcesoSancionInstrumento.
        /// </summary>
        /// <param name="procesoSancionInstrumentoDto">Objeto ProcesoSancionInstrumentoDto.</param>
        /// <returns></returns>
        public ProcesoSancionInstrumentoDto Update(ProcesoSancionInstrumentoDto procesoSancionInstrumentoDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(procesoSancionInstrumentoDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return procesoSancionInstrumentoDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de los instrumentos asociados a un proceso sancionatorio.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        public IList<ProcesoSancionInstrumentoDto> FetchAll(int procesoSancionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ProcesoSancionInstrumento.Where(i => i.ProcesoSancionId == procesoSancionId && i.EstadoRegistroId).ToList().ToDTOs();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de grabar un registro en la tabla ProcesoSancionInstrumento.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="instrumentoSmaId">Identificador del instrumento.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        public void Save(int procesoSancionId, int instrumentoSmaId, int usuarioId)
        {
            try
            {
                if (!Exists(procesoSancionId, instrumentoSmaId)) // No existe el registro.
                {
                    Add(new ProcesoSancionInstrumentoDto // Se genera una instancia del objeto ProcesoSancionInstrumentoDto.
                    {
                        ProcesoSancionId = procesoSancionId, // Se asocia el identificador del proceso sancionatorio.
                        InstrumentoSmaId = instrumentoSmaId, // Se asocia el identificador del instrumento.
                        Excepcion = false, // Se asocia el flag que corresponde a que el registro no es una excepción por sistema.
                        FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                        EstadoRegistroId = true, // Se asocia el flag de registro activo.
                        UsuarioId = usuarioId // Se asocia el identificador del usuario que realizó la acción.
                    }); // Se ingresa un nuevo registro en la tabla ProcesoSancionInstrumento.
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de desactivar los registros de la tabla ProcesoSancionInstrumento.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="instrumentoSmaId">Listado de instrumentos que no se eliminarán.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        public void Delete(int procesoSancionId, IEnumerable<int> instrumentoSmaId, int usuarioId)
        {
            try
            {
                var listadoEliminar = FetchAll(procesoSancionId).Where(i => !instrumentoSmaId.Contains(i.InstrumentoSmaId)).ToList(); // Se obtiene el listado de registros a eliminar.
                if (listadoEliminar.Any()) // Existen registros.
                {
                    foreach (var procesoSancionInstrumento in listadoEliminar) // Se recorre el listado.
                    {
                        procesoSancionInstrumento.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                        procesoSancionInstrumento.EstadoRegistroId = false; // Se desactiva el registro.
                        procesoSancionInstrumento.UsuarioId = usuarioId; // Se asocia el identificador del usuario que realizó la acción.
                        Update(procesoSancionInstrumento); // Se actualiza un registro de la tabla ProcesoSancionInstrumento.
                    }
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