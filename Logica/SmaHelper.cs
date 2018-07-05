using System;
using Logica.Models.Enum;
using LibreriaBaseSma.Base;
using System.Collections.Generic;

namespace Logica
{
    /// <summary>
    /// Clase que contiene funciones básicas del sistema.
    /// </summary>
    public class SmaHelper
    {
        #region Métodos
        /// <summary>
        /// Función que retorna un listado de enteros de los encargados de un proceso sancionatorio.
        /// </summary>
        /// <param name="instructorId">Identificador del instructor.</param>
        /// <param name="suplenteId">Identidicador del instructor suplente.</param>
        /// <param name="tecnicoId">Identificador del técnico.</param>
        /// <returns></returns>
        public static IEnumerable<Int32> ObtenerListaEncargado(int? instructorId, int? suplenteId, int? tecnicoId)
        {
            var lista = new List<Int32>();
            try
            {
                if (instructorId != null)
                    lista.Add((int)instructorId);
                if (suplenteId != null)
                    lista.Add((int)suplenteId);
                if (tecnicoId != null)
                    lista.Add((int)tecnicoId);
                return lista;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna los email de los usuarios que poseen perfil de jefatura.
        /// </summary>
        /// <returns></returns>
        public static String ObtenerCorreoJefatura()
        {
            return Functions.ObtenerCorreoUsuarioPorPerfil(new List<int>(new int[] { (byte)EnumPerfilSistema.Jefatura }));
        }

        /// <summary>
        /// Función que retorna un listado de usuarios que poseen el perfil de Jefatura.
        /// </summary>
        /// <returns></returns>
        public static IList<AutenticacionSma.Models.ViewModel.SmaUsuario> ObtenerJefatura()
        {
            return Functions.ObtenerUsuarioPorPerfil(new List<int>(new int[] { (byte)EnumPerfilSistema.Jefatura }));
        }
        #endregion
    }
}