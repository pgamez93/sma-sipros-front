using LibreriaBaseSma.Base;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    interface IUniversal
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        List<Año> ObtenerListaDeAños(int agno = 0);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        List<Año> ObtenerListaDeAñosDesc(int agno = 0);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        List<Mes> ObtenerListaDeMeses();

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <returns></returns>
        //List<Prioridad> ObtenerListaPrioridad();

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <returns></returns>
        //List<Opcion> ObtenerListaOpcion();
    }
}