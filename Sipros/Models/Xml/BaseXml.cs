using System;
using System.Collections.Generic;
using LibreriaBaseSma.Base;

namespace Sipros.Models.Xml
{
    public class BaseXml : BaseObject
    {
        #region Constructor
        public BaseXml()
        {
            fields.Clear();
            fields.Add("Id", Constants.NullString);
            fields.Add("Nombre", Constants.NullString);
        }
        #endregion

        #region Propiedades
        public String Id
        {
            get { return (String)fields["Id"]; }
            set { fields["Id"] = value; }
        }

        public String Nombre
        {
            get { return (String)fields["Nombre"]; }
            set { fields["Nombre"] = value; }
        }
        #endregion
    }

    public class BaseXmlCollection : BaseCollection<BaseXml> { }
}