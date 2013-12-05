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
    }
}