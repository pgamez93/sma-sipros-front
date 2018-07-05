using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IProgramaCumplimientoHistorialPublico.
    /// </summary>
    public class RProgramaCumplimientoHistorialPublico : IProgramaCumplimientoHistorialPublico
    {
        #region Propiedades
        private ProgramaCumplimientoHistorialPublicoDal programaCumplimientoHistorialPublicoDal = new ProgramaCumplimientoHistorialPublicoDal();
        #endregion

        #region Métodos
        public void Add(ProgramaCumplimientoHistorialPublicoDto programaCumplimientoHistorialPublicoDto)
        {
            try
            {
                programaCumplimientoHistorialPublicoDal.Add(programaCumplimientoHistorialPublicoDto);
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