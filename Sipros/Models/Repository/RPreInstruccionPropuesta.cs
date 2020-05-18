using System;
using DataAccessLayer;
using DataTransferObject.Dto;
using DataTransferObject.Model;
using Sipros.Models.IRepository;
using System.Collections.Generic;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IPreInstruccionPropuesta.
    /// </summary>
    public class RPreInstruccionPropuesta : IPreInstruccionPropuesta
    {
        #region Propiedades
        private PreInstruccionPropuestaDal preInstruccionPropuestaDal = new PreInstruccionPropuestaDal();
        #endregion

        #region Métodos
        public Boolean Exists(int id)
        {
            try
            {
                return preInstruccionPropuestaDal.Exists(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public PreInstruccionPropuestaDto GetById(int id)
        {
            try
            {
                return preInstruccionPropuestaDal.GetById(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public PreInstruccionPropuestaDto Add(PreInstruccionPropuestaDto preInstruccionPropuestaDto)
        {
            try
            {
                return preInstruccionPropuestaDal.Add(preInstruccionPropuestaDto);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public PreInstruccionPropuestaDto Update(PreInstruccionPropuestaDto preInstruccionPropuestaDto)
        {
            try
            {
                return preInstruccionPropuestaDal.Update(preInstruccionPropuestaDto);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<PreInstruccionPropuesta> FetchAllByPreInstruccionId(int id)
        {
            try
            {
                return preInstruccionPropuestaDal.FetchAllByPreInstruccionId(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public PreInstruccionPropuestaDto ObtenerUltimaPropuestaGenerada(int id)
        {
            try
            {
                return preInstruccionPropuestaDal.ObtenerUltimaPropuestaGenerada(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public PreInstruccionPropuestaDto ObtenerUltimaPropuestaAprobada(int id)
        {
            try
            {
                return preInstruccionPropuestaDal.ObtenerUltimaPropuestaAprobada(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Boolean ExistePropuestaSinRespuesta(int id)
        {
            try
            {
                return preInstruccionPropuestaDal.ExistePropuestaSinRespuesta(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<PreInstruccionPropuestaDto> ObtenerPropuestasSinRespuesta(int id)
        {
            try
            {
                return preInstruccionPropuestaDal.ObtenerPropuestasSinRespuesta(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<VWS_ListadoPropuestaDto> ObtenerPropuestasPendientes()
        {
            try
            {
                return preInstruccionPropuestaDal.ObtenerPropuestasPendientes();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<SPS_ListadoPropuestaPreInstruccion_ResultDto> ObtenerPropuestasPendientes(byte tipoPropuestaId)
        {
            try
            {
                return preInstruccionPropuestaDal.ObtenerPropuestasPendientes(tipoPropuestaId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<VWS_ListadoPropuestaDto> ObtenerPropuestasRespondidas(int año)
        {
            try
            {
                return preInstruccionPropuestaDal.ObtenerPropuestasRespondidas(año);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<SPS_ListadoPropuestaPreInstruccion_ResultDto> ObtenerPropuestasRespondidas(byte tipoPropuestaId, int año)
        {
            try
            {
                return preInstruccionPropuestaDal.ObtenerPropuestasRespondidas(tipoPropuestaId, año);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IEnumerable<Int32> ObtenerPreInstruccionPropuestaId(int usuarioId, IEnumerable<int> listadoPropuestaId)
        {
            try
            {
                return preInstruccionPropuestaDal.ObtenerPreInstruccionPropuestaId(usuarioId, listadoPropuestaId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IEnumerable<Int32> ObtenerPreInstruccionId(int usuarioId, IEnumerable<int> listadoPropuestaId)
        {
            try
            {
                return preInstruccionPropuestaDal.ObtenerPreInstruccionId(usuarioId, listadoPropuestaId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public PreInstruccionPropuesta Resumen(int id)
        {
            try
            {
                return preInstruccionPropuestaDal.Resumen(id);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}