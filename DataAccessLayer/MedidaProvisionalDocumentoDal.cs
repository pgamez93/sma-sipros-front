using System;
using System.Linq;
using DataAccessObject;
using System.Diagnostics;
using System.Data.Entity;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla MedidaProvisionalDocumento.
    /// </summary>
    public class MedidaProvisionalDocumentoDal
    {
        #region Métodos
        /// <summary>
        /// Función que valida si existe un registro en la tabla MedidaProvisionalDocumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla MedidaProvisionalDocumento.</param>
        /// <returns></returns>
        public Boolean Exists(int id)
        {
            try
            {
                using (var ctx = new SifEntities())
                {
                    return ctx.MedidaProvisionalDocumento.Any(p => p.MedidaProvisionalDocumentoId == id && p.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un registro de la tabla MedidaProvisionalDocumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla MedidaProvisionalDocumento.</param>
        /// <returns></returns>
        public MedidaProvisionalDocumentoDto GetById(int id)
        {
            try
            {
                using (var ctx = new SifEntities())
                {
                    return ctx.MedidaProvisionalDocumento.SingleOrDefault(p => p.MedidaProvisionalDocumentoId == id && p.EstadoRegistroId).ToDTO();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite agregar un registro en la tabla MedidaProvisionalDocumento.
        /// </summary>
        /// <param name="medidaProvisionalDocumentoDto">Objeto MedidaProvisionalDocumentoDto.</param>
        /// <returns></returns>
        public MedidaProvisionalDocumentoDto Add(MedidaProvisionalDocumentoDto medidaProvisionalDocumentoDto)
        {
            try
            {
                var medidaProvisionalDocumento = medidaProvisionalDocumentoDto.ToEntity();
                using (var ctx = new SifEntities())
                {
                    ctx.MedidaProvisionalDocumento.Add(medidaProvisionalDocumento);
                    ctx.SaveChanges();
                }
                return medidaProvisionalDocumento.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite modificar un registro de la tabla MedidaProvisionalDocumento.
        /// </summary>
        /// <param name="medidaProvisionalDocumentoDto">Objeto MedidaProvisionalDocumentoDto.</param>
        /// <returns></returns>
        public MedidaProvisionalDocumentoDto Update(MedidaProvisionalDocumentoDto medidaProvisionalDocumentoDto)
        {
            try
            {
                using (var ctx = new SifEntities())
                {
                    ctx.Entry(medidaProvisionalDocumentoDto.ToEntity()).State = EntityState.Modified;
                    ctx.SaveChanges();
                    return medidaProvisionalDocumentoDto;
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que permite obtener el orden del próximo documento de una medida provisional determinada.
        /// </summary>
        /// <param name="id">Identificador de la tabla MedidaProvisional.</param>
        /// <returns></returns>
        public Int32 ObtenerProximoNumeroOrden(int id)
        {
            try
            {
                using (var ctx = new SifEntities())
                {
                    int cantidad = ctx.MedidaProvisionalDocumento.Count(p => p.MedidaProvisionalId == id && p.EstadoRegistroId);
                    return (cantidad == 0) ? 1 : cantidad + 1;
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