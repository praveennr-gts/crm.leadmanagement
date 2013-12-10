using System.Runtime.Serialization;


namespace Gabriels.CRM.LeadService.Entities
{
    /// <summary>
    /// Class used for wrapping response messages.
    /// </summary>
    [DataContract]
    public class ResponseMessage
    {
        [DataMember]
        public bool Success { get; set; }

        [DataMember]
        public int IdLead { get; set; }

        //we should base the message on some enum so that client can handle the values properly
        [DataMember]
        public string Message { get; set; }
    }
}