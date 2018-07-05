using System;
using DataAccessObject;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla MedidaProvisionalDocumentoProcesoPublico.
    /// </summary>
    public class MedidaProvisionalDocumentoProcesoPublicoDal
    {
        #region Métodos
        /// <summary>
        /// Función que permite agregar un registro en la tabla MedidaProvisionalDocumentoProcesoPublicoDto.
        /// </summary>
        /// <param name="medidaProvisionalDocumentoProcesoPublicoDto">Objeto MedidaProvisionalDocumentoProcesoPublicoDto.</param>
        /// <returns></returns>
        public MedidaProvisionalDocumentoProcesoPublicoDto Add(MedidaProvisionalDocumentoProcesoPublicoDto medidaProvisionalDocumentoProcesoPublicoDto)
        {
            try
            {
                var mpDocumento = medidaProvisionalDocumentoProcesoPublicoDto.ToEntity();
                using (var ctx = new SifEntities())
                {
                    ctx.MedidaProvisionalDocumentoProcesoPublico.Add(mpDocumento);
                    ctx.SaveChanges();
                }
                return mpDocumento.ToDTO();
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