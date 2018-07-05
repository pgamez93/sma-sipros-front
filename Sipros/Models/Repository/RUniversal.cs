using LibreriaBaseSma.Base;
using Sipros.Models.IRepository;
using System.Collections.Generic;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IUniversal.
    /// </summary>
    public class RUniversal : IUniversal
    {
        #region Métodos
        public List<Año> ObtenerListaDeAños(int agno = 0)
        {
            Año año = new Año();
            return año.Lista(agno);
        }

        public List<Año> ObtenerListaDeAñosDesc(int agno = 0)
        {
            Año año = new Año();
            return año.Desendente(año.Lista(agno));
        }

        public List<Mes> ObtenerListaDeMeses()
        {
            return Mes.Lista();
        }

        //public List<Prioridad> ObtenerListaPrioridad()
        //{
        //    Prioridad prioridad = new Prioridad();
        //    return prioridad.Lista();
        //}

        //public List<Opcion> ObtenerListaOpcion()
        //{
        //    Opcion opcion = new Opcion();
        //    return opcion.Lista();
        //}
        #endregion
    }
}