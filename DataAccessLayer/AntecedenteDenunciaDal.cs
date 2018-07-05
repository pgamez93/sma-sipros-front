using System;
using System.IO;
using System.Linq;
using DataAccessObject;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.General;
using System.Collections.Generic;
using System.Xml.Serialization;
using DataTransferObject.Assembler;
using DataTransferObject.Model;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla AntecedenteDenuncia.
    /// </summary>
    public class AntecedenteDenunciaDal
    {
        #region Métodos
        /// <summary>
        /// Función que se encarga de validar si existe una denuncia derivada como antecedente de una pre-instrucción.
        /// </summary>
        /// <param name="id">Identificador de la denuncia.</param>
        /// <returns></returns>
        public Boolean ValidarExistenciaDenuncia(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.AntecedenteDenuncia.Any(d => d.DenunciaId == id && d.EstadoRegistroId);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }
        
        /// <summary>
        /// Función que permite ingresar denuncias asociadas a una propuesta al saco de antecedentes.
        /// </summary>
        /// <param name="denunciaPropuestaId">Identificador de la propuesta.</param>
        /// <returns></returns>
        public Proceso RegistrarAntecedenteDenuncia(int denunciaPropuestaId)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    var respuesta = ctx.SPI_AntecedenteDenuncia(denunciaPropuestaId).SingleOrDefault();
                    if (respuesta == null)
                        return null;
                    return new Proceso
                    {
                        Respuesta = (respuesta.Estado == 1),
                        Mensaje = respuesta.Mensaje
                    };
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de retorna una o más denuncias asociadas a una unidad fiscalizable determinada.
        /// </summary>
        /// <param name="id">Identificador de una unidad fiscalizable.</param>
        /// <returns></returns>
        public IList<Int32?> GetDenunciaByUnidadFiscalizableId(int id)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.SPS_AntecedenteDenunciaByUnidadFiscalizableId(id).ToList();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de retorna una o más denuncias coincidentes a los parámetros de búsqueda del formulario.
        /// </summary>
        /// <param name="textoBuscador">Texto del buscador.</param>
        /// <returns></returns>
        public IList<VWS_ListadoAntecedenteDenunciaDto> ListarDenunciaDisponible(string textoBuscador)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return
                        ctx.VWS_ListadoAntecedenteDenuncia.Where(
                            d =>
                                d.Expediente.Contains(textoBuscador) || d.Nombre.Contains(textoBuscador) ||
                                d.UnidadFiscalizable.Contains(textoBuscador)).ToList().ToDTOs();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de registros de denuncias derivadas a DSC filtrados a través de un buscador.
        /// </summary>
        /// <param name="nombreUnidadFiscalizable">Nombre de la unidad fiscalizable.</param>
        /// <param name="listadoRegion">Listado de regiones filtradas.</param>
        /// <param name="listadoComuna">Listado de comunas filtradas.</param>
        /// <param name="fechaInicio">Fecha de inicio de derivación de la denuncia.</param>
        /// <param name="fechaTermino">Fecha de término de derivación de la denuncia.</param>
        /// <param name="expediente">Expediente de una denuncia.</param>
        /// <returns></returns>
        public DenunciaCollection BuscarDenuncia(string nombreUnidadFiscalizable, string listadoRegion, string listadoComuna, DateTime? fechaInicio, DateTime? fechaTermino, string expediente)
        {
            
            try
            {
                var resultado = string.Empty;
                using (var ctx = new SiprosEntities())
                    resultado = ctx.SPS_BuscarDenuncia(nombreUnidadFiscalizable, listadoRegion, listadoComuna, fechaInicio, fechaTermino, expediente).SingleOrDefault();
                XmlSerializer serializer = new XmlSerializer(typeof(DenunciaCollection));
                if (string.IsNullOrEmpty(resultado))
                    return null;
                using (TextReader reader = new StringReader(resultado))
                    return (DenunciaCollection)serializer.Deserialize(reader);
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