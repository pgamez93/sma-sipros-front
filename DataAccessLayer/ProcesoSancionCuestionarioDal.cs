using System;
using DataAccessObject;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla ProcesoSancionCuestionario.
    /// </summary>
    public class ProcesoSancionCuestionarioDal
    {
        #region Métodos
        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionCuestionario.
        /// </summary>
        /// <param name="procesoSancionCuestionarioDto">Objeto ProcesoSancionCuestionarioDto.</param>
        /// <returns></returns>
        public ProcesoSancionCuestionarioDto Add(ProcesoSancionCuestionarioDto procesoSancionCuestionarioDto)
        {
            try
            {
                var procesoSancionCuestionario = procesoSancionCuestionarioDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ProcesoSancionCuestionario.Add(procesoSancionCuestionario);
                    ctx.SaveChanges();
                    return procesoSancionCuestionario.ToDTO();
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