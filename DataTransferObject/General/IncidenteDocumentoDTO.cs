using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace DataTransferObject.General
{

    public class EnviromentIncident
    {
        public IncidenteAmbientalDto incidenteAmbientalDto { get; set; }
        public List<IncidenteDocumento> documento { get; set; }
    }

    public class IncidenteDocumento
    {
        public int id { get; set; }
        public string original_name { get; set; }
        public string extension { get; set; }
        public string hashed_name { get; set; }
        public string key { get; set; }
        public string signed_url { get; set; }
        public DateTime? datetime { get; set; }
        public int type_id { get; set; }
        public string type_name { get; set; }
        public string error { get; set; }
    }

    public class IncidenteAmbientalDto
    {
        public int id { get; set; }
        public User user { get; set; }
        public Address address { get; set; }
        public Voucher voucher { get; set; }
        public List<Archivos> archivos { get; set; }
        public DateTime? datetime { get; set; }
        public string formType { get; set; }
        public Regulado regulado { get; set; }
        public string url_token { get; set; }
        public NoticeDescription noticeDescription { get; set; }
        public ContingencyPlanRca contingencyPlanRca { get; set; }
        public List<string> textAreaLugarAfectado { get; set; }
    }


    public class User
    {
        public string email { get; set; }
        public int? user_id { get; set; }
        public string fullName { get; set; }
        public string identifier { get; set; }
    }
    public class Address
    {
        public string textHuso { get; set; }
        public CmbCounty cmbCounty { get; set; }
        public string textAddress { get; set; }
        public decimal? textLatitud { get; set; }
        public decimal? textLongitud { get; set; }
        public string textCoordenadaEste { get; set; }
        public string textCoordenadaNorte { get; set; }
    }
    public class Voucher
    {
        public string url { get; set; }
        public string name { get; set; }
    }
    public class CmbCounty
    {
        public string cutId { get; set; }
        public string nombre { get; set; }
        public string comunaId { get; set; }
        public string regionId { get; set; }
        public string provinciaId { get; set; }
        public string regionName { get; set; }
    }
    public class Archivos
    {
        public Raw raw { get; set; }
        public string uid { get; set; }
        public string name { get; set; }
        public int size { get; set; }
        public string status { get; set; }
        public int percentage { get; set; }

    }
    public class Raw
    {
        public string uid { get; set; }
    }
    public class Regulado
    {
        public int id { get; set; }
        public int userId { get; set; }
        public int personaId { get; set; }
        public List<PermisosSAR> permisosSAR { get; set; }
        public string rutOriginal { get; set; }
        public string nombreRazonSocial { get; set; }
    }
    public class PermisosSAR
    {
        public string cargo { get; set; }
        public int sistemaId { get; set; }
        public string nombreSistema { get; set; }
        public string correoContacto { get; set; }
    }

    public class NoticeDescription
    {
        public DateTime dateHour { get; set; }
        public string textSizing { get; set; }
        public List<TransferTypesNotice> transferTypesNotice { get; set; }
        public int hasImplementMeasures { get; set; }
        public string textareaDescriptionNotice { get; set; }
        public string textareaImplementMeasures { get; set; }
        public List<TransferComponentAmbiental> transferComponentAmbiental { get; set; }
    }
    public class TransferTypesNotice
    {
        public string label { get; set; }
        public int value { get; set; }
    }
    public class TransferComponentAmbiental
    {
        public string label { get; set; }
        public int value { get; set; }
    }
    public class ValueTransferComponentAmbiental
    {
        public int? padre { get; set; }
        public int estado { get; set; }
        public string emision { get; set; }
        public string receptor { get; set; }
        public int componenteambientalid { get; set; }
        public string nombrecomponenteambiental { get; set; }
    }
    public class ContingencyPlanRca
    {
        public List<AssociatedRCARCA> associatedRCARCA { get; set; }
        public int hascontingencyPlan { get; set; }
    }
    public class AssociatedRCARCA
    {
        public int id { get; set; }
        public string rca { get; set; }
        public string action { get; set; }
        public string extractorca { get; set; }
        public string nroconciderando { get; set; }
        public unidadesFiscalizables unidadFiscalizable { get; set; }
        public int unidadFiscalizableId { get; set; }
        public int? asscociatedRCARCAAnio { get; set; }
        public List<unidadesFiscalizables> unidadesFiscalizables { get; set; }
        public List<AsscociatedRCARCARegion> asscociatedRCARCARegion { get; set; }
        public string asscociatedRCARCAAutoridad { get; set; }
        public int asscociatedRCARCAInstrumentoSmaId { get; set; }
    }
    public class unidadesFiscalizables
    {
        public string nombre { get; set; }
        public int usuarioId { get; set; }
        public bool vinculada { get; set; }
        public string complemento { get; set; }
        public bool interRegional { get; set; }
        public int estadoEdicionId { get; set; }
        public int? categoriaEconomicaId { get; set; }
        public int unidadFiscalizableId { get; set; }
        public int? subCategoriaEconomicaId { get; set; }
        public string categoriaEconomicaNombre { get; set; }
        public int unidadFiscalizableEstadoId { get; set; }
        public string subCategoriaEconomicaNombre { get; set; }
        public int? unidadFiscalizablePrefijoId { get; set; }
    }
    public class AsscociatedRCARCARegion
    {
        public int orden { get; set; }
        public string sigla { get; set; }
        public string nombre { get; set; }
        public int? comunas { get; set; }
        public int regionId { get; set; }
        public int regionNumero { get; set; }
    }
}
