using System;
using DataAccessObject;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla PreInstruccionBitacora.
    /// </summary>
    public class PreInstruccionBitacoraDal
    {
        #region Métodos
        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionBitacora.
        /// </summary>
        /// <param name="preInstruccionBitacoraDto">Objeto PreInstruccionBitacoraDto.</param>
        /// <returns></returns>
        public PreInstruccionBitacoraDto Add(PreInstruccionBitacoraDto preInstruccionBitacoraDto)
        {
            try
            {
                var preInstruccionBitacora = PreInstruccionBitacoraAssembler.ToEntity(preInstruccionBitacoraDto);
                using (var ctx = new SiprosEntities())
                {
                    ctx.PreInstruccionBitacora.Add(preInstruccionBitacora);
                    ctx.SaveChanges();
                }
                return PreInstruccionBitacoraAssembler.ToDTO(preInstruccionBitacora);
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