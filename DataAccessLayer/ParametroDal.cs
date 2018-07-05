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
    /// Clase que contiene las funciones de acceso a la tabla Parametro.
    /// </summary>
    public class ParametroDal
    {
        #region Métodos
        public ParametroDto Get(string nombreParametro)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ParametroAssembler.ToDTO(ctx.Parametro.SingleOrDefault(r => r.Nombre == nombreParametro));
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }
        #endregion
    }
}