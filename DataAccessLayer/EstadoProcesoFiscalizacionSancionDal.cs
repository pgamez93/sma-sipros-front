using System;
using System.Linq;
using DataAccessObject;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using System.Collections.Generic;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla EstadoProcesoFiscalizacionSancion.
    /// </summary>
    public class EstadoProcesoFiscalizacionSancionDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna una lista de los estados de los procesos de fiscalización en DSC.
        /// </summary>
        /// <returns></returns>
        public IList<EstadoProcesoFiscalizacionSancionDto> FetchAll()
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    return ctx.EstadoProcesoFiscalizacionSancion.Where(e => e.EstadoRegistroId).ToList().ToDTOs();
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