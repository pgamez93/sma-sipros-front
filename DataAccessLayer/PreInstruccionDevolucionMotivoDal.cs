using System;
using System.Linq;
using DataAccessObject;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla PreInstruccionDevolucionMotivo.
    /// </summary>
    public class PreInstruccionDevolucionMotivoDal
    {
        #region Métodos
        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionDevolucionMotivo.
        /// </summary>
        /// <param name="preInstruccionDevolucionMotivoDto">Objeto PreInstruccionDevolucionMotivoDto.</param>
        /// <returns></returns>
        public PreInstruccionDevolucionMotivoDto Add(PreInstruccionDevolucionMotivoDto preInstruccionDevolucionMotivoDto)
        {
            try
            {
                var preInstruccionDevolucionMotivo = preInstruccionDevolucionMotivoDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.PreInstruccionDevolucionMotivo.Add(preInstruccionDevolucionMotivo);
                    ctx.SaveChanges();
                }
                return preInstruccionDevolucionMotivo.ToDTO();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        /// <summary>
        /// Funcion que obtiene el motivo de una devolución determinada
        /// </summary>
        /// <param name="preInstruccionDevolucionId">Identtificador de la devolución</param>
        /// <returns></returns>
        public Int32 ObtenerTipoDevolucionMotivoId(int preInstruccionDevolucionId)
        {
            using (var ctx = new SiprosEntities())
                return ctx.PreInstruccionDevolucionMotivo.FirstOrDefault(p => p.PreInstruccionDevolucionId == preInstruccionDevolucionId && p.EstadoRegistro).TipoDevolucionMotivoId;
        }
        #endregion
    }
}