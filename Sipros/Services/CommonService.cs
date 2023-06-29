using System;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using System.Threading.Tasks;
using DataTransferObject.Dto;
using System.Collections.Generic;
using System.Linq;
using Sipros.Models.IRepository;
using Sipros.Models.Repository;

namespace Sipros.Services
{
    public class CommonService : ICommonService
    {
        #region Propiedades
        private readonly IAntecedente _antecedenteRepository = new RAntecedente();
        #endregion

        #region Methods
        public async Task<List<CategoriaClasificacionInfraccionDto>> CategoriaClasificacionInfraccionFetchAll()
        {
            return await SmaHelper.ConsumeGetRestService<List<CategoriaClasificacionInfraccionDto>>(Functions.ObtenerValorAppSettings("CategoriaClasificacionInfraccionFetchAll"));
        }

        public async Task<List<ClasificacionInfraccionDto>> ClasificacionInfraccionFetchAll()
        {
            return await SmaHelper.ConsumeGetRestService<List<ClasificacionInfraccionDto>>(Functions.ObtenerValorAppSettings("ClasificacionInfraccionFetchAll"));
        }

        public async Task<Boolean> CopiarArchivoMinio(dynamic objBucket)
        {
            try
            {
                return await Functions.ConsumePostRestService<dynamic>(Functions.ObtenerValorAppSettings("MinioCopyObjectAsync"), objBucket);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return false;
            }
        }

        public async Task<List<InfraccionDto>> InfraccionFetchAll()
        {
            return await SmaHelper.ConsumeGetRestService<List<InfraccionDto>>(Functions.ObtenerValorAppSettings("InfraccionFetchAll"));
        }

        public async Task<List<SancionDto>> SancionFetchAll()
        {
            return await SmaHelper.ConsumeGetRestService<List<SancionDto>>(Functions.ObtenerValorAppSettings("SancionFetchAll"));
        }

        public List<SPS_BuscarAntecedenteByUnidadFiscalizableId_ResultDto> ObtenerOtrosAntecedentes(IEnumerable<int> unidadFiscalizableId, IEnumerable<DataTransferObject.Model.Antecedente> antecedentesAsociados)
        {
            List<Tuple<int, string>> lstAntecedentes = new List<Tuple<int, string>>();
            List<SPS_BuscarAntecedenteByUnidadFiscalizableId_ResultDto> resultOtrosAntecedentes = new List<SPS_BuscarAntecedenteByUnidadFiscalizableId_ResultDto>();
            foreach (var antecedente in antecedentesAsociados)
                lstAntecedentes.Add(new Tuple<int, string>(antecedente.AntecedenteId, antecedente.Tipo));
            if (unidadFiscalizableId.Count() > 0)
            {
                foreach (var ufId in unidadFiscalizableId)
                {
                    var antecedentesUF = _antecedenteRepository.GetAntecedenteByUnidadFiscalizableId(ufId);
                    foreach (var item in antecedentesUF)
                    {
                        var antecedente = lstAntecedentes.FirstOrDefault(a => a.Item1 == item.AntecedenteId && a.Item2 == item.Tipo);
                        if (antecedente == null)
                            resultOtrosAntecedentes.Add(item);
                    }
                }
            }
            return resultOtrosAntecedentes;
        }
        #endregion
    }
}