using System.Runtime.Serialization;

namespace DataTransferObject.General
{
    [DataContract]
    public class Token
    {
        [DataMember]
        public string token { get; set; }
        [DataMember]
        public string expiration { get; set; }
    }
}