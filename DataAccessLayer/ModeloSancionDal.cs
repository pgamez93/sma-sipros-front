using System;
using System.IO;
using System.Linq;
using DataAccessObject;
using System.Data.Entity;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using System.Xml.Serialization;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla ModeloSancion.
    /// </summary>
    public class ModeloSancionDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro activo en la tabla ModeloSancion.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionVersionId">Identificador de la tabla ProcesoSancionVersion.</param>
        /// <returns></returns>
        public Boolean Exists(int procesoSancionId, int procesoSancionVersionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancion.Any(m => m.ProcesoSancionId == procesoSancionId && m.ProcesoSancionVersionId == procesoSancionVersionId && m.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla ModeloSancion.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionVersionId">Identificador de la tabla ProcesoSancionVersion.</param>
        /// <returns></returns>
        public ModeloSancionDto Get(int procesoSancionId, int procesoSancionVersionId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancion.SingleOrDefault(m => m.ProcesoSancionId == procesoSancionId && m.ProcesoSancionVersionId == procesoSancionVersionId && m.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla ModeloSancion.
        /// </summary>
        /// <param name="modeloSancionDto">Objeto ModeloSancionDto.</param>
        /// <returns></returns>
        public ModeloSancionDto Add(ModeloSancionDto modeloSancionDto)
        {
            try
            {
                var modeloSancion = modeloSancionDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ModeloSancion.Add(modeloSancion);
                    ctx.SaveChanges();
                }
                return modeloSancion.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla ModeloSancion.
        /// </summary>
        /// <param name="modeloSancionDto">Objeto ModeloSancionDto.</param>
        /// <returns></returns>
        public ModeloSancionDto Update(ModeloSancionDto modeloSancionDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.Entry(modeloSancionDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return modeloSancionDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna el resumen de un modelo sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        public DataTransferObject.Model.ModeloSancion Resumen(int procesoSancionId)
        {
            var resultado = string.Empty;
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(DataTransferObject.Model.ModeloSancion));
                using (var ctx = new SiprosEntities())
                    resultado = ctx.SPS_ModeloSancionTerminado(procesoSancionId).SingleOrDefault();
                if (string.IsNullOrEmpty(resultado))
                    return null;
                using (TextReader reader = new StringReader(resultado))
                    return (DataTransferObject.Model.ModeloSancion)serializer.Deserialize(reader);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna el resumen completo de un modelo sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionVersionId">Identificador de la tabla ProcesoSancionVersion.</param>
        /// <returns></returns>
        public DataTransferObject.Model.ModeloSancion ResumenCompleto(int procesoSancionId, int procesoSancionVersionId)
        {
            var resultado = string.Empty;
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(DataTransferObject.Model.ModeloSancion));
                using (var ctx = new SiprosEntities())
                    resultado = ctx.SPS_ModeloSancion(procesoSancionId, procesoSancionVersionId).SingleOrDefault();
                if (string.IsNullOrEmpty(resultado))
                    return null;
                using (TextReader reader = new StringReader(resultado))
                    return (DataTransferObject.Model.ModeloSancion)serializer.Deserialize(reader);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Método que permite desactivar la versión activa de un modelo sancionatorio.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionVersionId">Identificador de la tabla ProcesoSancionVersion.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        public void DesactivarModeloSancion(int procesoSancionId, int procesoSancionVersionId, int usuarioId)
        {
            try
            {
                var modeloSancion = Get(procesoSancionId, procesoSancionVersionId); // Se obtiene un registro de la tabla ModeloSancion.
                if (modeloSancion != null) // Existe el registro.
                {
                    modeloSancion.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                    modeloSancion.EstadoRegistroId = false; // Se desactiva el registro.
                    modeloSancion.UsuarioId = usuarioId; // Se asocia el identificador del usuario.
                    Update(modeloSancion); // Se actualiza un registro de la tabla ModeloSancion.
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