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
    /// Clase que contiene las funciones de acceso a la tabla ModeloSancionComponenteAfectacionCircunstancia.
    /// </summary>
    public class ModeloSancionComponenteAfectacionCircunstanciaDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla ModeloSancionComponenteAfectacionCircunstancia.
        /// </summary>
        /// <param name="modeloSancionComponenteAfectacionId">Identificador de la tabla ModeloSancionComponenteAfectacion.</param>
        /// <param name="circunstanciaValorSeriedadId">Identificador de la circunstancia del valor de seriedad.</param>
        /// <returns></returns>
        public Boolean Exists(int modeloSancionComponenteAfectacionId, byte circunstanciaValorSeriedadId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.ModeloSancionComponenteAfectacionCircunstancia.Any(p => p.ModeloSancionComponenteAfectacionId == modeloSancionComponenteAfectacionId && p.CircunstanciaValorSeriedadId == circunstanciaValorSeriedadId && p.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla ModeloSancionComponenteAfectacionCircunstancia.
        /// </summary>
        /// <param name="modeloSancionComponenteAfectacionCircunstanciaDto">Objeto ModeloSancionComponenteAfectacionCircunstanciaDto.</param>
        /// <returns></returns>
        public ModeloSancionComponenteAfectacionCircunstanciaDto Add(ModeloSancionComponenteAfectacionCircunstanciaDto modeloSancionComponenteAfectacionCircunstanciaDto)
        {
            try
            {
                var modeloSancionComponenteAfectacionCircunstancia = modeloSancionComponenteAfectacionCircunstanciaDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ModeloSancionComponenteAfectacionCircunstancia.Add(modeloSancionComponenteAfectacionCircunstancia);
                    ctx.SaveChanges();
                }
                return modeloSancionComponenteAfectacionCircunstancia.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de desactivar los registros de la tabla ProcesoSancionHechoMateriaReceptor.
        /// </summary>
        /// <param name="modeloSancionComponenteAfectacionId">Identificador de la tabla ModeloSancionComponenteAfectacion.</param>
        /// <param name="circunstanciaValorSeriedadId">Listado de cuerpos receptores que no se eliminarán.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        public void Delete(int modeloSancionComponenteAfectacionId, IEnumerable<byte> circunstanciaValorSeriedadId, int usuarioId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    var listado = ctx.ModeloSancionComponenteAfectacionCircunstancia.Where(r => r.ModeloSancionComponenteAfectacionId == modeloSancionComponenteAfectacionId && !circunstanciaValorSeriedadId.Contains(r.CircunstanciaValorSeriedadId) && r.EstadoRegistroId).ToList();
                    if (listado.Count > 0) // Existen registros.
                    {
                        foreach (var item in listado) // Se recorre el listado.
                        {
                            item.FechaRegistro = DateTime.Now;
                            item.EstadoRegistroId = false;
                            item.UsuarioId = usuarioId;
                            ctx.Entry(item).State = EntityState.Modified;
                            ctx.SaveChanges();
                        }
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