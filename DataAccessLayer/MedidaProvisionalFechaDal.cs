using System;
using System.Xml;
using System.Linq;
using System.Xml.Linq;
using DataAccessObject;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Model;
using System.Collections.Generic;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla MedidaProvisionalFecha.
    /// </summary>
    public class MedidaProvisionalFechaDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna una bitácora de hitos asociados a una medida provisional determinada.
        /// </summary>
        /// <param name="id">Identificador de la tabla MedidaProvisional.</param>
        public IList<DatoMedidaProvisionalFechaCalendario> FetchAllByMedidaProvisionalFechaCalendarioId(int id)
        {
            var doc = new XmlDocument();
            var csql = string.Empty;
            try
            {
                string sql = String.Format("EXEC [Sif].[dbo].[SPS_MedidaProvisionalFechasCalendario] {0}", id);
                using (var ctx = new SifEntities())
                    csql = ctx.Database.SqlQuery<String>(sql).SingleOrDefault();
                if (string.IsNullOrEmpty(csql))
                    return new List<DatoMedidaProvisionalFechaCalendario>();
                doc.LoadXml(csql);
                return MapearObjetoFechasCalendario(XDocument.Parse(doc.OuterXml));
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }
        #endregion

        #region MapearObjeto
        private IList<DatoMedidaProvisionalFechaCalendario> MapearObjetoFechasCalendario(XDocument xDocument)
        {
            try
            {
                return (from x in xDocument.Elements("MedidaProvisionalFechaCollection").Elements("MedidaProvisionalFecha")
                        select new DataTransferObject.Model.DatoMedidaProvisionalFechaCalendario
                        {
                            MedidaProvisionalId = Convert.ToInt32(Xml.GetValorElemento(x, "MedidaProvisionalId")), // Se obtiene la información básica de la MP.    
                            MedidaProvisionalFechaId = Convert.ToInt32(Xml.GetValorElemento(x, "MedidaProvisionalFechaId")), // Se obtiene sancionatorio id
                            FechaInicio = Convert.ToDateTime(Xml.GetValorElemento(x, "FechaInicio")),
                            FechaFin = Convert.ToDateTime(Xml.GetValorElemento(x, "FechaFin")),
                            FechaTipo = Xml.GetValorElemento(x, "TipoFecha"),
                            Usuario = Xml.GetValorElemento(x, "Usuario"), // Se obtiene sancionatorio id               
                            UsuarioId = Convert.ToInt32(Xml.GetValorElemento(x, "UsuarioId")) // Se obtienen las bitacoras de MP.                            
                        }).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}