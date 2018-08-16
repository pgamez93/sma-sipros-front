using System;
using System.Linq;
using System.Diagnostics;
using Sipros.Models.Enum;
using LibreriaBaseSma.Base;
using Sipros.Models.IRepository;
using System.Collections.Generic;
using LibreriaBaseSma.SidenService;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface ISiden.
    /// </summary>
    public class RSiden : ISiden
    {
        #region Métodos
        public Proceso AsociarDenunciadoPorFormulacionCargos(List<int> denunciaId, List<int> personaId, int usuarioId)
        {
            try
            {
                using (var ws = new ServiceClient("EndPointTcpSiden"))
                    return ws.AsociarDenunciadoPorFormulacionCargos(denunciaId, personaId, usuarioId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public Proceso FinalizarDenunciaPorFormulacionCargos(List<int> denunciaId, Documento documento, int usuarioId)
        {
            try
            {
                using (var ws = new ServiceClient("EndPointTcpSiden"))
                    return ws.FinalizarDenunciaPorFormulacionCargos(denunciaId, documento, usuarioId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public Denuncia GetDenunciaById(int id)
        {
            try
            {
                using (var ws = new ServiceClient("EndPointTcpSiden"))
                    return ws.ObtenerDenunciaPorId(new List<int>() { id }).FirstOrDefault();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<Denuncia> GetDenunciaById(IEnumerable<int> id)
        {
            try
            {
                using (var ws = new ServiceClient("EndPointTcpSiden"))
                    return ws.ObtenerDenunciaPorId(id.ToList());
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<Denuncia> GetDenunciaByUnidadFiscalizableIdRegionId(IList<int> unidadFiscalizableId, IList<int> regionId)
        {
            try
            {
                using (var ws = new ServiceClient("EndPointTcpSiden"))
                    return ws.ObtenerDenunciaPorUnidadFiscalizableIdRegionId(((unidadFiscalizableId.Count > 0) ? unidadFiscalizableId.ToList() : null), ((regionId.Count > 0) ? regionId.ToList() : null));
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public DenunciaPropuesta GetPropuestaById(int id)
        {
            try
            {
                using (var ws = new ServiceClient("EndPointTcpSiden"))
                    return ws.GetPropuestaById(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<DenunciaPropuesta> ListarPropuestaPendientePreInstruccion()
        {
            try
            {
                using (var ws = new ServiceClient("EndPointTcpSiden"))
                    return ws.ListarPropuestaPendientePreInstruccion();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<DenunciaPropuesta> ListarPropuestaPreInstruccion(int añoPropuesta)
        {
            try
            {
                using (var ws = new ServiceClient("EndPointTcpSiden"))
                    return ws.ListarPropuestaPreInstruccion(añoPropuesta);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public Proceso RespuestaPropuestaPreInstruccion(int propuestaId, bool respuesta, string detalle, int usuarioId)
        {
            try
            {
                using (var ws = new ServiceClient("EndPointTcpSiden"))
                    return ws.RespuestaPropuestaPreInstruccion(propuestaId, respuesta, detalle, usuarioId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public Boolean ExisteAutodenuncia(List<int> id)
        {
            try
            {
                return GetDenunciaById(id).Any(d => d.Tipologia.TipologiaId == (byte)EnumDenunciaTipologia.Autodenuncia);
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