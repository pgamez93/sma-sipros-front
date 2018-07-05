using System;

namespace DataTransferObject.Model
{
    public class Bitacora
    {
        public int BitacoraId { get; set; }
        public DateTime Fecha { get; set; }
        public string Titulo { get; set; }
        public string Detalle { get; set; }
        public bool Hito { get; set; }
        public string Usuario { get; set; }
    }
}