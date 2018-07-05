using System;
using DataAccessObject;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla PreInstruccionFecha.
    /// </summary>
    public class PreInstruccionFechaDal
    {
        #region Métodos
        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionFecha.
        /// </summary>
        /// <param name="preInstruccionFechaDto">Objeto PreInstruccionFechaDto.</param>
        /// <returns></returns>
        public PreInstruccionFechaDto Add(PreInstruccionFechaDto preInstruccionFechaDto)
        {
            try
            {
                var preInstruccionFecha = preInstruccionFechaDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.PreInstruccionFecha.Add(preInstruccionFecha);
                    ctx.SaveChanges();
                }
                return preInstruccionFecha.ToDTO();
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