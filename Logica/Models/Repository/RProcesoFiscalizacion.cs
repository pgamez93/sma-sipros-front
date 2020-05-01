using System;
using DataAccessLayer;
using DataTransferObject.Model;
using Logica.Models.IRepository;

namespace Logica.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IProcesoFiscalizacion.
    /// </summary>
    public class RProcesoFiscalizacion : IProcesoFiscalizacion
    {
        #region Propiedades
        AntecedenteDal antecedenteDal = new AntecedenteDal();
        #endregion

        #region Métodos
        public Antecedente GetById(int id)
        {
            return antecedenteDal.GetProcesoFiscalizacionById(id);
        }
        #endregion
    }
}