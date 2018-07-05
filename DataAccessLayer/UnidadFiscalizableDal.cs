using System;
using System.Linq;
using DataAccessObject;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Model;
using System.Collections.Generic;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla UnidadFiscalizable.
    /// </summary>
    public class UnidadFiscalizableDal
    {
        #region Métodos
        /// <summary>
        /// Función que retorna las unidades fiscalizables cercanas a un punto y radio determinado.
        /// </summary>
        /// <param name="latitud">Latitud de la unidad fiscalizable.</param>
        /// <param name="longitud">Longitud de la unidad fiscalizable.</param>
        /// <param name="radio">Radio de búsqueda.</param>
        /// <returns></returns>
        public IList<DataTransferObject.Model.UnidadFiscalizable> BuscarUnidadesFiscalizablesCercanas(double latitud, double longitud, int radio)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {

                    return ctx.Database.SqlQuery<DataTransferObject.Model.UnidadFiscalizable>("EXEC [SistemaUnidadFiscalizable].[dbo].[SPS_UnidadesFiscalizablesCercanas] @p0, @p1, @p2", latitud, longitud, radio).ToList();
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