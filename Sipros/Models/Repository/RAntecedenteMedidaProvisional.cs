using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;
using System.Collections.Generic;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IAntecedenteMedidaProvisional.
    /// </summary>
    public class RAntecedenteMedidaProvisional : IAntecedenteMedidaProvisional
    {
        #region Propiedades
        private AntecedenteMedidaProvisionalDal antecedenteMedidaProvisionalDal = new AntecedenteMedidaProvisionalDal();
        #endregion

        #region Métodos
        public void Delete(int medidaProvisionalId, int usuarioId)
        {
            try
            {
                antecedenteMedidaProvisionalDal.Delete(medidaProvisionalId, usuarioId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<SPS_AntecedenteMedidaProvisional_ResultDto> ListarMedidaProvisionalDisponible(string textoBuscador)
        {
            try
            {
                return antecedenteMedidaProvisionalDal.ListarMedidaProvisionalDisponible(textoBuscador);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public IList<SPS_AntecedenteMedidaProvisionalByUnidadFiscalizableId_ResultDto> ListarMedidaProvisionalByUnidadFiscalizableId(int id)
        {
            try
            {
                return antecedenteMedidaProvisionalDal.ListarMedidaProvisionalByUnidadFiscalizableId(id);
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