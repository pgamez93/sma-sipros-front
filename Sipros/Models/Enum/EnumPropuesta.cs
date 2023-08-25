
namespace Sipros.Models.Enum
{
    public enum EnumAntecedenteTipo
    {
        Denuncia = 1,
        ProcesoFiscalizacion = 2,
        MedidaProvisional = 3,
        ReporteSeguimiento = 4,
        ActividadAdministrativa = 5,
        PreInstruccion = 6,
        ProcesoSancion = 7
    }

    public enum EnumPropuestaOrigen
    {
        PreInstruccion = 1,
        ProcedimientoSancionatorio = 2
    }

    public enum EnumPropuestaTipo
    {
        PropuestaDerivacion = 1,
        CreacionPreIntruccion = 2,
        PropuestaPlanificacion = 3
    }

    public enum EnumMemorandumOrigen
    {
        PreInstruccion = 1,
        ProcesoSancion = 2
    }

    public enum EnumDocumentoTipo
    {
        General = 1,
        Comprobante = 2,
        Memorandum = 3
    }
}