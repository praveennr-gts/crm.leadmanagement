using Newtonsoft.Json;
using System.Runtime.Serialization;
using System.Text;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
    /// <summary>
    /// SyncContact used to synchronize with Real Plus - reSource API
    /// </summary>
    [DataContract(Name = "customer") ]
	public class SyncContact
    {
        /// <summary>
        /// Contact's agent email
        /// </summary>
        /// <value>Contact's agent email</value>
        [DataMember(Name = "agentEmail", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "agentEmail")]
        public string AgentEmail { get; set; }

        /// <summary>
        /// Id
        /// </summary>
        /// <value>Id</value>
        [DataMember(Name = "id", EmitDefaultValue = true)]
        [JsonProperty(PropertyName = "id")]
        public long? Id { get; set; }

        /// <summary>
        /// SyncedContactId
        /// </summary>
        /// <value>Id</value>
        [DataMember(Name = "syncedContactId", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "syncedContactId")]
        public long? SyncedContactId { get; set; }

        /// <summary>
        /// First Name
        /// </summary>
        /// <value>First Name</value>
        [DataMember(Name = "firstName", EmitDefaultValue = true)]
        [JsonProperty(PropertyName = "firstName")]
        public string FirstName { get; set; }

        /// <summary>
        /// Last Name
        /// </summary>
        /// <value>Last Name</value>
        [DataMember(Name = "lastName", EmitDefaultValue = true)]
        [JsonProperty(PropertyName = "lastName")]
        public string LastName { get; set; }

        /// <summary>
        /// Contact's title
        /// </summary>
        /// <value>Contact's title</value>
        [DataMember(Name = "title", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "title")]
        public string Title { get; set; }

		//TODO: see if we can sync this from ContactPhone

        /// <summary>
        /// Contact's primary phone
        /// </summary>
        /// <value>Contact's primary phone</value>
        [DataMember(Name = "primaryPhone", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "primaryPhone")]
        public string PrimaryPhone { get; set; }

        /// <summary>
        /// Contact's mobile phone
        /// </summary>
        /// <value>Contact's mobile phone</value>
        [DataMember(Name = "mobilePhone", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "mobilePhone")]
        public string MobilePhone { get; set; }

        /// <summary>
        /// Contact's work phone
        /// </summary>
        /// <value>Contact's work phone</value>
        [DataMember(Name = "workPhone", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "workPhone")]
        public string WorkPhone { get; set; }

        /// <summary>
        /// Contact's email
        /// </summary>
        /// <value>Contact's email</value>
        [DataMember(Name = "email", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "email")]
        public string Email { get; set; }

		//TODO: see if we can sync with first ContactAddress

        /// <summary>
        /// Contact's address
        /// </summary>
        /// <value>Contact's address</value>
        [DataMember(Name = "address1", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "address1")]
        public string Address1 { get; set; }

        /// <summary>
        /// Contact's address (2)
        /// </summary>
        /// <value>Contact's address (2)</value>
        [DataMember(Name = "address2", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "address2")]
        public string Address2 { get; set; }

        /// <summary>
        /// Contact's city
        /// </summary>
        /// <value>Contact's city</value>
        [DataMember(Name = "city", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "city")]
        public string City { get; set; }

        /// <summary>
        /// Contact's state
        /// </summary>
        /// <value>Contact's state</value>
        [DataMember(Name = "state", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "state")]
        public string State { get; set; }

        /// <summary>
        /// Contact's zip code
        /// </summary>
        /// <value>Contact's zip code</value>
        [DataMember(Name = "zip", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "zip")]
        public string Zip { get; set; }

        //TODO: see if we can sync with first ContactNote

        /// <summary>
        /// Notes about this contact
        /// </summary>
        /// <value>Notes about this contact</value>
        [DataMember(Name = "notes", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "notes")]
        public string Notes { get; set; }


        /// <summary>
        /// Get the string representation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class Contact {\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
            sb.Append("  FirstName: ").Append(FirstName).Append("\n");
            sb.Append("  LastName: ").Append(LastName).Append("\n");
            sb.Append("  Title: ").Append(Title).Append("\n");
            sb.Append("  PrimaryPhone: ").Append(PrimaryPhone).Append("\n");
            sb.Append("  MobilePhone: ").Append(MobilePhone).Append("\n");
            sb.Append("  WorkPhone: ").Append(WorkPhone).Append("\n");
            sb.Append("  Email: ").Append(Email).Append("\n");
            sb.Append("  AgentEmail: ").Append(AgentEmail).Append("\n");
            sb.Append("  Adress1: ").Append(Address1).Append("\n");
            sb.Append("  Adress2: ").Append(Address2).Append("\n");
            sb.Append("  City: ").Append(City).Append("\n");
            sb.Append("  State: ").Append(State).Append("\n");
            sb.Append("  Zip: ").Append(Zip).Append("\n");
            sb.Append("  Notes: ").Append(Notes).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Get the JSON string representation of the object
        /// </summary>
        /// <returns>JSON string presentation of the object</returns>
        public string ToJson()
        {
            return JsonConvert.SerializeObject(this, Formatting.Indented);
        }
    }
}