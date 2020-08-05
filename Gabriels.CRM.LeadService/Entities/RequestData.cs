using System.Runtime.Serialization;

namespace Gabriels.CRM.LeadService.Entities
{
    [System.Runtime.Serialization.DataContract]
    public class RequestData
    {
        [DataMember]
        public string IdUser { get; set; }
        [DataMember]
        public string IdWebsite { get; set; }
        [DataMember]
        public string UserEmail { get; set; }
        [DataMember]
        public string UserName { get; set; }
        [DataMember]
        public string UserPhone { get; set; }
        [DataMember]
        public string UserMessage { get; set; }
        [DataMember]
        public string RecordId { get; set; }
        [DataMember]
        public string DateTime1 { get; set; }
        [DataMember]
        public string DateTime2 { get; set; }
        [DataMember]
        public string DateTime3 { get; set; }
        [DataMember]
        public string RecipientAgentId { get; set; }
        [DataMember]
        public string RecordType { get; set; }
        [DataMember]
        public string Referrer { get; set; }
    }
}