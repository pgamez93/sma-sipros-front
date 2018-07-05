using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Logica.Models
{
    [DataContract]
    public class ProcesoSancion
    {
        [DataMember]
        public int ProcesoSancionId { get; set; }
        [DataMember]
        public string Expediente { get; set; }
        [DataMember]
        public DateTime FechaInicio { get; set; }
        [DataMember]
        public DateTime? FechaTermino { get; set; }
        [DataMember]
        public Estado Estado { get; set; }
        [DataMember]
        public List<Persona> Personas { get; set; }
        [DataMember]
        public List<Documento> Documentos { get; set; }
        [DataMember]
        public List<UnidadFiscalizable> UnidadesFiscalizables { get; set; }
        [DataMember]
        public List<DataTransferObject.Model.Hecho> Hechos { get; set; }

        public static explicit operator ProcesoSancion(DataTransferObject.Model.DatoProcesoSancion datoProcesoSancion)
        {
            var procesoSancion = new ProcesoSancion
            {
                ProcesoSancionId = datoProcesoSancion.ProcesoSancion.ProcesoSancionId,
                Expediente = datoProcesoSancion.ProcesoSancion.Expediente,
                FechaInicio = datoProcesoSancion.ProcesoSancion.FechaInicio,
                FechaTermino = datoProcesoSancion.ProcesoSancion.FechaTermino,
                Estado = new Estado { EstadoId = datoProcesoSancion.Estado.EstadoId, Nombre = datoProcesoSancion.Estado.Nombre }
            };
            if (datoProcesoSancion.Personas != null)
            {
                var listadoPersona = new List<Persona>();
                foreach (var item in datoProcesoSancion.Personas)
                    listadoPersona.Add((Persona)item);
                procesoSancion.Personas = listadoPersona;
            }
            if (datoProcesoSancion.Documentos != null)
            {
                var listadoDocumento = new List<Documento>();
                foreach (var item in datoProcesoSancion.Documentos)
                    listadoDocumento.Add((Documento)item);
                procesoSancion.Documentos = listadoDocumento;
            }
            if (datoProcesoSancion.UnidadesFiscalizables != null)
            {
                var listadoUnidadFiscalizable = new List<UnidadFiscalizable>();
                foreach (var item in datoProcesoSancion.UnidadesFiscalizables)
                    listadoUnidadFiscalizable.Add((UnidadFiscalizable)item);
                procesoSancion.UnidadesFiscalizables = listadoUnidadFiscalizable;
            }
            if (datoProcesoSancion.Hechos != null)
            {
                procesoSancion.Hechos = new List<DataTransferObject.Model.Hecho>();
                foreach (var hecho in datoProcesoSancion.Hechos)
                {
                    procesoSancion.Hechos.Add(hecho);
                }
            }
            return procesoSancion;
        }

        public static explicit operator ProcesoSancion(DataTransferObject.Model.ProcesoSancionPdC datoProcesoSancion)
        {
            if (datoProcesoSancion == null)
            {
                return null;
            }

            var procesoSancion = new ProcesoSancion
            {
                ProcesoSancionId = datoProcesoSancion.ProcesoSancionId,
                Expediente = datoProcesoSancion.Expediente,
                FechaInicio = datoProcesoSancion.FechaInicio,
                FechaTermino = datoProcesoSancion.FechaTermino,
                Estado = datoProcesoSancion.Estado != null ? new Estado { EstadoId = datoProcesoSancion.Estado.EstadoId, Nombre = datoProcesoSancion.Estado.Nombre } : null
            };

            if (datoProcesoSancion.Personas != null)
            {
                var listadoPersona = new List<Persona>();
                if (datoProcesoSancion != null && datoProcesoSancion.Personas != null && datoProcesoSancion.Personas.Persona != null)
                {
                    foreach (var item in datoProcesoSancion.Personas.Persona)
                        listadoPersona.Add((Persona)item);
                }
                procesoSancion.Personas = listadoPersona;
            }
            if (datoProcesoSancion.Documentos != null && datoProcesoSancion.Documentos.Items != null)
            {
                var listadoDocumento = new List<Documento>();
                foreach (var item in datoProcesoSancion.Documentos.Items)
                    listadoDocumento.Add((Documento)item);
                procesoSancion.Documentos = listadoDocumento;
            }
            if (datoProcesoSancion.UnidadesFiscalizables != null && datoProcesoSancion.UnidadesFiscalizables.UnidadFiscalizable != null)
            {
                var listadoUnidadFiscalizable = new List<UnidadFiscalizable>();
                foreach (var item in datoProcesoSancion.UnidadesFiscalizables.UnidadFiscalizable)
                    listadoUnidadFiscalizable.Add((UnidadFiscalizable)item);
                procesoSancion.UnidadesFiscalizables = listadoUnidadFiscalizable;
            }
            if (datoProcesoSancion.UnidadesFiscalizablesPdC != null && datoProcesoSancion.UnidadesFiscalizablesPdC.UnidadFiscalizable != null)
            {
                var listadoUnidadFiscalizable = new List<UnidadFiscalizable>();
                foreach (var item in datoProcesoSancion.UnidadesFiscalizablesPdC.UnidadFiscalizable)
                    listadoUnidadFiscalizable.Add((UnidadFiscalizable)item);
                procesoSancion.UnidadesFiscalizables = listadoUnidadFiscalizable;
            }
            if (datoProcesoSancion.HechosInfraccionales != null && datoProcesoSancion.HechosInfraccionales.Hecho != null)
            {
                procesoSancion.Hechos = new List<DataTransferObject.Model.Hecho>();
                foreach (var hechoInfraccional in datoProcesoSancion.HechosInfraccionales.Hecho)
                {
                    procesoSancion.Hechos.Add(hechoInfraccional);
                }
            }
            return procesoSancion;
        }
    }
}