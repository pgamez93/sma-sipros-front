using System;
using DataAccessObject;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla ProcesoSancionUnidadFiscalizable.
    /// </summary>
    public class ProcesoSancionUnidadFiscalizableDal
    {
        #region Métodos
        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionUnidadFiscalizable.
        /// </summary>
        /// <param name="procesoSancionUnidadFiscalizableDto">Objeto ProcesoSancionUnidadFiscalizableDto.</param>
        /// <returns></returns>
        public ProcesoSancionUnidadFiscalizableDto Add(ProcesoSancionUnidadFiscalizableDto procesoSancionUnidadFiscalizableDto)
        {
            try
            {
                var procesoSancionUnidadFiscalizable = procesoSancionUnidadFiscalizableDto.ToEntity();
                using (var ctx = new SiprosEntities())
                {
                    ctx.ProcesoSancionUnidadFiscalizable.Add(procesoSancionUnidadFiscalizable);
                    ctx.SaveChanges();
                }
                return procesoSancionUnidadFiscalizable.ToDTO();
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