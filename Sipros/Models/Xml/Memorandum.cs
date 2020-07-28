using System;
using LibreriaBaseSma.Base;

namespace Sipros.Models.Xml
{
    public class PersonaMemorandum
    {
        #region Atributos
        public string Nombre { get; set; }
        public string Cargo { get; set; }
        public int PersonaId { get; set; }
        #endregion
    }

    public class EncabezadoMemorandum : BaseObject
    {
        #region Constructor
        public EncabezadoMemorandum()
        {
            fields.Clear();
            fields.Add("Materia", Constants.NullString);
            fields.Add("Destinatario", Constants.NullString);
            fields.Add("DestinatarioId", Constants.NullInt);
            fields.Add("CargoDestinatario", Constants.NullString);
            fields.Add("Remitente", Constants.NullString);
            fields.Add("RemitenteId", Constants.NullInt);
            fields.Add("CargoRemitente", Constants.NullString);
            fields.Add("Antecedente", Constants.NullString);
        }
        #endregion

        #region Propiedades
        public String Materia
        {
            get { return (String)fields["Materia"]; }
            set { fields["Materia"] = value; }
        }

        public String Destinatario
        {
            get { return (String)fields["Destinatario"]; }
            set { fields["Destinatario"] = value; }
        }
		
		public Int32 DestinatarioId
        {
            get { return (Int32)fields["DestinatarioId"]; }
            set { fields["DestinatarioId"] = value; }
        }

        public String CargoDestinatario
        {
            get { return (String)fields["CargoDestinatario"]; }
            set { fields["CargoDestinatario"] = value; }
        }

        public String Remitente
        {
            get { return (String)fields["Remitente"]; }
            set { fields["Remitente"] = value; }
        }

        public Int32 RemitenteId
        {
            get { return (Int32)fields["RemitenteId"]; }
            set { fields["RemitenteId"] = value; }
        }

        public String CargoRemitente
        {
            get { return (String)fields["CargoRemitente"]; }
            set { fields["CargoRemitente"] = value; }
        }
        public String Antecedente
        {
            get { return (String)fields["Antecedente"]; }
            set { fields["Antecedente"] = value; }
        }
        #endregion
    }

    public class ParrafoMemorandum : BaseObject
    {
        #region Constructor
        public ParrafoMemorandum()
        {
            fields.Clear();
            fields.Add("Numero", Constants.NullString);
            fields.Add("Tipo", Constants.NullString);
            fields.Add("Texto", Constants.NullString);
        }
        #endregion

        #region Propiedades
        public String Numero
        {
            get { return (String)fields["Numero"]; }
            set { fields["Numero"] = value; }
        }

        public String Tipo
        {
            get { return (String)fields["Tipo"]; }
            set { fields["Tipo"] = value; }
        }

        public String Texto
        {
            get { return (String)fields["Texto"]; }
            set { fields["Texto"] = value; }
        }
        #endregion
    }

    public class MotivoMemorandum : BaseObject
    {
        #region Constructor
        public MotivoMemorandum()
        {
            fields.Clear();
            fields.Add("Texto", Constants.NullString);
        }
        #endregion

        #region Propiedades
        public String Texto
        {
            get { return (String)fields["Texto"]; }
            set { fields["Texto"] = value; }
        }
        #endregion
    }

    public class ParrafoMemorandumCollection : BaseCollection<ParrafoMemorandum> { }

    public class MotivoMemorandumCollection : BaseCollection<MotivoMemorandum> { }
}