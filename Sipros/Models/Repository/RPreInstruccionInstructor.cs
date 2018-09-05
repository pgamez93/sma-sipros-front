using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;
using System.Collections.Generic;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IPreInstruccionInstructor.
    /// </summary>
    public class RPreInstruccionInstructor : IPreInstruccionInstructor
    {
        #region Propiedades
        private PreInstruccionInstructorDal preInstruccionInstructorDal = new PreInstruccionInstructorDal();
        #endregion

        #region Métodos
        public PreInstruccionInstructorDto GetById(int id)
        {
            try
            {
                return preInstruccionInstructorDal.GetById(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public PreInstruccionInstructorDto GetByPreInstruccionId(int id)
        {
            try
            {
                return preInstruccionInstructorDal.GetByPreInstruccionId(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public PreInstruccionInstructorDto Add(PreInstruccionInstructorDto preInstruccionInstructorDto)
        {
            try
            {
                return preInstruccionInstructorDal.Add(preInstruccionInstructorDto);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public PreInstruccionInstructorDto Update(PreInstruccionInstructorDto preInstruccionInstructorDto)
        {
            try
            {
                return preInstruccionInstructorDal.Update(preInstruccionInstructorDto);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Boolean ValidarEncargadoPreInstruccion(int preInstruccionId, int usuarioId)
        {
            try
            {
                return preInstruccionInstructorDal.ValidarEncargadoPreInstruccion(preInstruccionId, usuarioId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<SPS_PreInstruccionHistorialInstructor_ResultDto> ObtenerListadoHistoricoEncargados(int id)
        {
            try
            {
                return preInstruccionInstructorDal.ObtenerListadoHistoricoEncargados(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<SPS_InformacionInstructorByPreInstruccionId_ResultDto> ObtenerInformacionInstructor(IEnumerable<int> preInstruccionId)
        {
            try
            {
                return preInstruccionInstructorDal.ObtenerInformacionInstructor(string.Join(",", preInstruccionId));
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