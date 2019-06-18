using System;
using LibreriaBaseSma.Base;

namespace Sipros.Models.Xml
{
    public class Antecedente : BaseObject
    {
        #region Constructor
        public Antecedente()
        {
            fields.Clear();
            fields.Add("AntecedenteId", Constants.NullString);
            fields.Add("Tipo", Constants.NullString);
            fields.Add("Detalle", Constants.NullString);
            fields.Add("Expediente", Constants.NullString);
            fields.Add("Nombre", Constants.NullString);
            fields.Add("FechaRegistro", Constants.NullString);
            fields.Add("Estado", Constants.NullString);
            fields.Add("PreInstruccionId", Constants.NullString);
            fields.Add("Agrupada", Constants.NullString);
        }
        #endregion

        #region Propiedades
        public String AntecedenteId
        {
            get { return (String)fields["AntecedenteId"]; }
            set { fields["AntecedenteId"] = value; }
        }

        public String Tipo
        {
            get { return (String)fields["Tipo"]; }
            set { fields["Tipo"] = value; }
        }

        public String Detalle
        {
            get { return (String)fields["Detalle"]; }
            set { fields["Detalle"] = value; }
        }

        public String Expediente
        {
            get { return (String)fields["Expediente"]; }
            set { fields["Expediente"] = value; }
        }

        public String Nombre
        {
            get { return (String)fields["Nombre"]; }
            set { fields["Nombre"] = value; }
        }

        public String FechaRegistro
        {
            get { return (String)fields["FechaRegistro"]; }
            set { fields["FechaRegistro"] = value; }
        }

        public String Estado
        {
            get { return (String)fields["Estado"]; }
            set { fields["Estado"] = value; }
        }

        public String PreInstruccionId
        {
            get { return (String)fields["PreInstruccionId"]; }
            set { fields["PreInstruccionId"] = value; }
        }

        public String Agrupada
        {
            get { return (String)fields["Agrupada"]; }
            set { fields["Agrupada"] = value; }
        }
        #endregion
    }

    public class AntecedenteCollection : BaseCollection<Antecedente> { }
}