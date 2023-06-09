using System;
using System.Collections.Generic;
using LibreriaBaseSma.Base;

namespace Sipros.Models.Xml
{
    public class SolicitudPreInstruccion : Encargado
    {
        #region Constructor
        public SolicitudPreInstruccion()
        {
            fields.Clear();
            fields.Add("UnidadesFiscalizables", Constants.NullString);
            fields.Add("Antecedentes", Constants.NullString);
        }
        #endregion

        #region Propiedades
        public String UnidadesFiscalizables
        {
            get { return (String)fields["UnidadesFiscalizables"]; }
            set { fields["UnidadesFiscalizables"] = value; }
        }

        public String Antecedentes
        {
            get { return (String)fields["Antecedentes"]; }
            set { fields["Antecedentes"] = value; }
        }
        #endregion
    }

    public class SolicitudPreInstruccionCollection : BaseCollection<SolicitudPreInstruccion> { }
}