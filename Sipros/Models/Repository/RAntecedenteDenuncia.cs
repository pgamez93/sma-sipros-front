using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Model;
using Sipros.Models.IRepository;
using System.Collections.Generic;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IAntecedenteDenuncia.
    /// </summary>
    public class RAntecedenteDenuncia : IAntecedenteDenuncia
    {
        #region Propiedades
        private AntecedenteDenunciaDal antecedenteDenunciaDal = new AntecedenteDenunciaDal();
        #endregion

        #region Métodos
        public IList<Int32?> GetDenunciaByUnidadFiscalizableId(int id)
        {
            try
            {
                return antecedenteDenunciaDal.GetDenunciaByUnidadFiscalizableId(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<VWS_ListadoAntecedenteDenunciaDto> ListarDenunciaDisponible(string textoBuscador)
        {
            try
            {
                return antecedenteDenunciaDal.ListarDenunciaDisponible(textoBuscador);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<Denuncia> BuscarDenuncia(string nombreUnidadFiscalizable, int[] listadoRegion, int[] listadoComuna, DateTime? fechaInicio, DateTime? fechaTermino, string expediente)
        {
            try
            {
                IList<Denuncia> listadoDenuncia = new List<Denuncia>();
                var resultadoBusqueda = antecedenteDenunciaDal.BuscarDenuncia(nombreUnidadFiscalizable, (listadoRegion != null) ? string.Join(",", listadoRegion) : null, (listadoComuna != null) ? string.Join(",", listadoComuna) : null, fechaInicio, fechaTermino, expediente); // Se obtiene un listado de denuncias.
                if (resultadoBusqueda != null) // Existen resultados.
                    foreach (var denuncia in resultadoBusqueda.DenunciaXml) // Se recorre el listado.
                        listadoDenuncia.Add((Denuncia)denuncia);
                return listadoDenuncia;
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