using Newtonsoft.Json;
using System;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Runtime.Serialization;

namespace Gabriels.CRM.ApplicationService.Models.ContactsApi
{
    /// <summary>
    /// Contact used to synchronize with DE Intranet => Contacts API
    /// </summary>
    [DataContract(Namespace = "", Name = "Contact")]
    public class Contact
    {
        /// <summary>
        /// Contact's agent email
        /// </summary>
        /// <value>Contact's agent email</value>
        [DataMember(Name = "AgentEmail", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "agentEmail")]
        public string AgentEmail { get; set; }

        /// <summary>
        /// Contact's agent id
        /// </summary>
        /// <value>Contact's agent id</value>
        [DataMember(Name = "AgentId", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "agentId")]
        public string AgentId { get; set; }

        /// <summary>
        /// Contact's id
        /// </summary>
        /// <value>Id</value>
        [DataMember(Name = "ContactId", EmitDefaultValue = true)]
        [JsonProperty(PropertyName = "contactId")]
        public int ContactId { get; set; }

        /// <summary>
        /// First Name
        /// </summary>
        /// <value>First Name</value>
        [DataMember(Name = "FirstName", EmitDefaultValue = true)]
        [JsonProperty(PropertyName = "firstName")]
        public string FirstName { get; set; }

        /// <summary>
        /// Last Name
        /// </summary>
        /// <value>Last Name</value>
        [DataMember(Name = "LastName", EmitDefaultValue = true)]
        [JsonProperty(PropertyName = "lastName")]
        public string LastName { get; set; }

        /// <summary>
        /// Contact's title
        /// </summary>
        /// <value>Contact's title</value>
        [DataMember(Name = "Title", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "title")]
        public string Title { get; set; }

        /// <summary>
        /// Contact's primary phone
        /// </summary>
        /// <value>Contact's primary phone</value>
        [DataMember(Name = "Phone", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "phone")]
        public string Phone { get; set; }

        /// <summary>
        /// Contact's mobile phone
        /// </summary>
        /// <value>Contact's mobile phone</value>
        [DataMember(Name = "MobilePhone", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "mobilePhone")]
        public string MobilePhone { get; set; }

        /// <summary>
        /// Contact's work phone
        /// </summary>
        /// <value>Contact's work phone</value>
        [DataMember(Name = "WorkPhone", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "workPhone")]
        public string WorkPhone { get; set; }

        /// <summary>
        /// Contact's email
        /// </summary>
        /// <value>Contact's email</value>
        [DataMember(Name = "Email", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "email")]
        public string Email { get; set; }

        /// <summary>
        /// Contact's address
        /// </summary>
        /// <value>Contact's address</value>
        [DataMember(Name = "Address1", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "address1")]
        public string Address1 { get; set; }

        /// <summary>
        /// Contact's address (2)
        /// </summary>
        /// <value>Contact's address (2)</value>
        [DataMember(Name = "Address2", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "address2")]
        public string Address2 { get; set; }

        /// <summary>
        /// Contact's city
        /// </summary>
        /// <value>Contact's city</value>
        [DataMember(Name = "City", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "city")]
        public string City { get; set; }

        /// <summary>
        /// Contact's state
        /// </summary>
        /// <value>Contact's state</value>
        [DataMember(Name = "State", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "state")]
        public string State { get; set; }

        /// <summary>
        /// Contact's zip code
        /// </summary>
        /// <value>Contact's zip code</value>
        [DataMember(Name = "Zip", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "zip")]
        public string Zip { get; set; }

        /// <summary>
        /// Notes about this contact
        /// </summary>
        /// <value>Notes about this contact</value>
        [DataMember(Name = "Notes", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "notes")]
        public string Notes { get; set; }

        /// <summary>
        /// Contact's birthday
        /// </summary>
        /// <value>Contact's birthday</value>
        [DataMember(Name = "Birthday", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "birthday ")]
        public string Birthday { get; set; }

        /// <summary>
        /// Contact's anniversary
        /// </summary>
        /// <value>Contact's anniversary</value>
        [DataMember(Name = "Anniversary", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "anniversary  ")]
        public string Anniversary { get; set; }

        /// <summary>
        /// Contact's info last modified date
        /// </summary>
        /// <value>Contact's info last modified date</value>
        [DataMember(Name = "DateModified", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "dateModified  ")]
        public DateTime DateModified { get; set; }

        /// <summary>
        /// Constructor with no parameters used for Mapper
        /// </summary>
        public Contact()
        { }

        /// <summary>
        /// Initializes a new instance of the <see cref="Contact" /> class.
        /// </summary>
        /// <param name="contactId">contactId (required).</param>
        /// <param name="firstName">firstName (required).</param>
        /// <param name="lastName">lastName (required).</param>
        /// <param name="title">title.</param>
        /// <param name="phone">phone.</param>
        /// <param name="mobilePhone">mobilePhone.</param>
        /// <param name="workPhone">workPhone.</param>
        /// <param name="email">email.</param>
        /// <param name="agentEmail">agent's email</param>
        /// <param name="agentId">agent's id</param>
        /// <param name="address1">address1.</param>
        /// <param name="address2">address2.</param>
        /// <param name="city">city.</param>
        /// <param name="state">state.</param>
        /// <param name="zip">zip.</param>
        /// <param name="notes">notes.</param>
        /// <param name="birthday"></param>
        /// <param name="anniversary"></param>
        public Contact(int contactId, string firstName, string lastName, string title, string phone,
            string mobilePhone, string workPhone, string email, string agentEmail, string agentId, string address1,
            string address2, string city, string state, string zip, string notes, string birthday, string anniversary)
        {
            // to ensure "id" is required
            if (contactId > 0)
            {
                ContactId = contactId;
            }
            else
            {
                throw new InvalidDataException("id is a required property for SyncContact and cannot be null");

            }

            // to ensure "firstName" is required (not null)
            if (firstName != null)
            {
                FirstName = firstName;
            }
            else
            {
                throw new InvalidDataException("firstName is a required property for SyncContact and cannot be null");
            }

            // to ensure "lastName" is required (not null)
            if (lastName != null)
            {
                LastName = lastName;
            }
            else
            {
                throw new InvalidDataException("lastName is a required property for SyncContact and cannot be null");
            }

            Title = title;
            Phone = phone;
            MobilePhone = mobilePhone;
            WorkPhone = workPhone;
            Email = email;
            AgentEmail = agentEmail;
            AgentId = agentId;
            Address1 = address1;
            Address2 = address2;
            City = city;
            State = state;
            Zip = zip;
            Notes = notes;
            Birthday = birthday;
            Anniversary = anniversary;
        }
    }
}
