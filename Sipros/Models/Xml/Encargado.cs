using System;
using LibreriaBaseSma.Base;

namespace Sipros.Models.Xml
{
    public class Encargado : BaseObject
    {
        #region Constructor
        public Encargado()
        {
            fields.Clear();
            fields.Add("TitularId", Constants.NullString);
            fields.Add("Titular", Constants.NullString);
            fields.Add("SuplenteId", Constants.NullString);
            fields.Add("Suplente", Constants.NullString);
            fields.Add("TecnicoId", Constants.NullString);
            fields.Add("Tecnico", Constants.NullString);
        }
        #endregion

        #region Propiedades
        public String TitularId
        {
            get { return (String)fields["TitularId"]; }
            set { fields["TitularId"] = value; }
        }

        public String Titular
        {
            get { return (String)fields["Titular"]; }
            set { fields["Titular"] = value; }
        }

        public String SuplenteId
        {
            get { return (String)fields["SuplenteId"]; }
            set { fields["SuplenteId"] = value; }
        }

        public String Suplente
        {
            get { return (String)fields["Suplente"]; }
            set { fields["Suplente"] = value; }
        }

        public String TecnicoId
        {
            get { return (String)fields["TecnicoId"]; }
            set { fields["TecnicoId"] = value; }
        }

        public String Tecnico
        {
            get { return (String)fields["Tecnico"]; }
            set { fields["Tecnico"] = value; }
        }
        #endregion
    }
}