using System;

namespace DataTransferObject.Model
{
    public class FuenteEmisora
    {
        public int FuenteEmisoraId { get; set; }
        public string Nombre { get; set; }
        public string NombreRazonSocial { get; set; }
        public string Rut { get; set; }
        public Base TipoFuente { get; set; }
        public Base SubTipoFuente { get; set; }
        public string OtroSubtipoFuente { get; set; }
        public int UnidadFiscalizableId { get; set; }
    }
}