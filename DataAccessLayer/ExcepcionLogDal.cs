using System;
using DataAccessObject;
using DataTransferObject.Dto;
using DataTransferObject.Assembler;

namespace DataAccessLayer
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla ExcepcionLog.
    /// </summary>
    public class ExcepcionLogDal
    {
        #region Métodos
        /// <summary>
        /// Función que permite agregar un registro en la tabla ExcepcionLog.
        /// </summary>
        /// <param name="excepcionLogDto">Objeto ExcepcionLogDto.</param>
        /// <returns></returns>
        public void Add(ExcepcionLogDto excepcionLogDto)
        {
            try
            {
                using (var ctx = new SiprosEntities())
                {
                    ctx.ExcepcionLog.Add(excepcionLogDto.ToEntity());
                    ctx.SaveChanges();
                }
            }
            catch (Exception)
            {
                // No hacer nada.
            }
        }
        #endregion
    }
}