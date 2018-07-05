using System;
using DataAccessObject;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla ProcesoSancionHistorialPublico.
    /// </summary>
    public class ProcesoSancionHistorialPublicoDal
    {
        #region Métodos
        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionHistorialPublico.
        /// </summary>
        /// <param name="procesoSancionHistorialPublicoDto">Objeto ProcesoSancionHistorialPublicoDto.</param>
        /// <returns></returns>
        public void Add(ProcesoSancionHistorialPublicoDto procesoSancionHistorialPublicoDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.ProcesoSancionHistorialPublico.Add(procesoSancionHistorialPublicoDto.ToEntity());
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