using System;
using System.Linq;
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
    /// Clase que implementa los métodos de la interface IAntecedente.
    /// </summary>
    public class RAntecedente : IAntecedente
    {
        #region Propiedades
        private AntecedenteDal antecedenteDal = new AntecedenteDal();
        #endregion

        #region Métodos
        public Antecedente GetDenunciaById(int id)
        {
            return antecedenteDal.GetDenunciaById(id);
        }

        public Antecedente GetProcesoFiscalizacionById(int id)
        {
            return antecedenteDal.GetProcesoFiscalizacionById(id);
        }

        public IList<Antecedente> GetProcesoFiscalizacionById(IList<int> listadoId)
        {
            try
            {
                var listadoAntecedente = new List<Antecedente>();
                if (listadoId.Any())
                    foreach (var id in listadoId)
                        listadoAntecedente.Add(GetProcesoFiscalizacionById(id));
                return listadoAntecedente;
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public Antecedente GetMedidaProvisionalById(int id)
        {
            return antecedenteDal.GetMedidaProvisionalById(id);
        }

        public IList<SPS_BuscarAntecedenteByUnidadFiscalizableId_ResultDto> GetAntecedenteByUnidadFiscalizableId(int id)
        {
            return antecedenteDal.GetAntecedenteByUnidadFiscalizableId(id);
        }

        public Antecedente GetReporteSeguimientoById(int id)
        {
            return antecedenteDal.GetReporteSeguimientoById(id);
        }
        #endregion
    }
}