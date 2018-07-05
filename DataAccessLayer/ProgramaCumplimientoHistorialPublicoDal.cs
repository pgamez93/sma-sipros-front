using System;
using DataAccessObject;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla ProgramaCumplimientoHistorialPublico.
    /// </summary>
    public class ProgramaCumplimientoHistorialPublicoDal
    {
        #region Métodos
        /// <summary>
        /// Método que permite agregar un registro en la tabla ProgramaCumplimientoHistorialPublico.
        /// </summary>
        /// <param name="programaCumplimientoHistorialPublicoDto">Objeto ProgramaCumplimientoHistorialPublicoDto.</param>
        /// <returns></returns>
        public void Add(ProgramaCumplimientoHistorialPublicoDto programaCumplimientoHistorialPublicoDto)
        {
            try
            {
                var programaCumplimientoHistorialPublico = programaCumplimientoHistorialPublicoDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ProgramaCumplimientoHistorialPublico.Add(programaCumplimientoHistorialPublico);
                    ctx.SaveChanges();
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