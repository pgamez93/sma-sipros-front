using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IProcesoSancionInstructor.
    /// </summary>
    public class RProcesoSancionInstructor : IProcesoSancionInstructor
    {
        #region Propiedades
        private ProcesoSancionInstructorDal procesoSancionInstructorDal = new ProcesoSancionInstructorDal();
        #endregion

        #region Métodos
        public ProcesoSancionInstructorDto GetById(int id)
        {
            try
            {
                return procesoSancionInstructorDal.GetById(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ProcesoSancionInstructorDto GetByProcesoSancionId(int id)
        {
            try
            {
                return procesoSancionInstructorDal.GetByProcesoSancionId(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ProcesoSancionInstructorDto Add(ProcesoSancionInstructorDto procesoSancionInstructorDto)
        {
            try
            {
                return procesoSancionInstructorDal.Add(procesoSancionInstructorDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public ProcesoSancionInstructorDto Update(ProcesoSancionInstructorDto procesoSancionInstructorDto)
        {
            try
            {
                return procesoSancionInstructorDal.Update(procesoSancionInstructorDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }
        
        public Boolean ValidarEncargadoProcesoSancion(int procesoSancionId, int usuarioId)
        {
            try
            {
                return procesoSancionInstructorDal.ValidarEncargadoProcesoSancion(procesoSancionId, usuarioId);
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