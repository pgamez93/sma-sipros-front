using System;

namespace Sipros.Models.ApiRest.Sipros
{
    public class FechaDTO
    {
        public int Id { get; set; }
        public BaseDTO Tipo { get; set; }
        public DateTime Fecha { get; set; }
    }
}