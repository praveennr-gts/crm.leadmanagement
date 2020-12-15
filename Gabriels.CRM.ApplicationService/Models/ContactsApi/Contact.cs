using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Runtime.Serialization;
using System.Text;

namespace Gabriels.CRM.ApplicationService.Models.ContactsApi
{
    /// <summary>
    /// Contact used to synchronize with DE Intranet => Contacts API
    /// </summary>
    [DataContract(Name = "contact")]
    public class Contact : IEquatable<Contact>, IValidatableObject
    {
        /// <summary>
        /// Contact's agent email
        /// </summary>
        /// <value>Contact's agent email</value>
        [DataMember(Name = "agentEmail", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "agentEmail")]
        public string AgentEmail { get; set; }

        /// <summary>
        /// Contact's agent id
        /// </summary>
        /// <value>Contact's agent id</value>
        [DataMember(Name = "agentId", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "agentId")]
        public string AgentId { get; set; }

        /// <summary>
        /// Contact's id
        /// </summary>
        /// <value>Id</value>
        [DataMember(Name = "contactId", EmitDefaultValue = true)]
        [JsonProperty(PropertyName = "contactId")]
        public int ContactId { get; set; }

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

        /// <summary>
        /// Contact's primary phone
        /// </summary>
        /// <value>Contact's primary phone</value>
        [DataMember(Name = "phone", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "phone")]
        public string Phone { get; set; }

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

        /// <summary>
        /// Notes about this contact
        /// </summary>
        /// <value>Notes about this contact</value>
        [DataMember(Name = "notes", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "notes")]
        public string Notes { get; set; }

        /// <summary>
        /// Contact's birthday
        /// </summary>
        /// <value>Contact's birthday</value>
        [DataMember(Name = "birthday", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "birthday ")]
        public string Birthday { get; set; }

        /// <summary>
        /// Contact's anniversary
        /// </summary>
        /// <value>Contact's anniversary</value>
        [DataMember(Name = "anniversary", EmitDefaultValue = false)]
        [JsonProperty(PropertyName = "anniversary  ")]
        public string Anniversary { get; set; }

        /// <summary>
        /// Contact's info last modified date
        /// </summary>
        /// <value>Contact's info last modified date</value>
        [DataMember(Name = "dateModified", EmitDefaultValue = false)]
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

        /// <summary>
        /// Get the string representation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class Contact {\n");
            sb.Append("  Id: ").Append(ContactId).Append("\n");
            sb.Append("  FirstName: ").Append(FirstName).Append("\n");
            sb.Append("  LastName: ").Append(LastName).Append("\n");
            sb.Append("  Title: ").Append(Title).Append("\n");
            sb.Append("  Phone: ").Append(Phone).Append("\n");
            sb.Append("  MobilePhone: ").Append(MobilePhone).Append("\n");
            sb.Append("  WorkPhone: ").Append(WorkPhone).Append("\n");
            sb.Append("  Email: ").Append(Email).Append("\n");
            sb.Append("  AgentEmail: ").Append(AgentEmail).Append("\n");
            sb.Append("  AgentId: ").Append(AgentId).Append("\n");
            sb.Append("  Adress1: ").Append(Address1).Append("\n");
            sb.Append("  Adress2: ").Append(Address2).Append("\n");
            sb.Append("  City: ").Append(City).Append("\n");
            sb.Append("  State: ").Append(State).Append("\n");
            sb.Append("  Zip: ").Append(Zip).Append("\n");
            sb.Append("  Notes: ").Append(Notes).Append("\n");
            sb.Append("  Birthday: ").Append(Birthday).Append("\n");
            sb.Append("  Anniversary: ").Append(Anniversary).Append("\n");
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

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        /// <param name="input">Object to be compared</param>
        /// <returns>Boolean</returns>
        public override bool Equals(object input)
        {
            return Equals(input as Contact);
        }

        /// <summary>
        /// Returns true if SyncContact instances are equal
        /// </summary>
        /// <param name="input">Instance of SyncContact to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(Contact input)
        {
            return input != null &&
                   (ContactId == input.ContactId || ContactId > 0 && ContactId.Equals(input.ContactId)) &&
                   (FirstName == input.FirstName || FirstName != null && FirstName.Equals(input.FirstName)) &&
                   (LastName == input.LastName || LastName != null && LastName.Equals(input.LastName)) &&
                   (Title == input.Title || Title != null && Title.Equals(input.Title)) &&
                   (Phone == input.Phone || Phone != null && Phone.Equals(input.Phone)) &&
                   (MobilePhone == input.MobilePhone || MobilePhone != null && MobilePhone.Equals(input.MobilePhone)) &&
                   (WorkPhone == input.WorkPhone || WorkPhone != null && WorkPhone.Equals(input.WorkPhone)) &&
                   (Email == input.Email || Email != null && Email.Equals(input.Email)) &&
                   (AgentEmail == input.AgentEmail || AgentEmail != null && AgentEmail.Equals(input.AgentEmail)) &&
                   (AgentId == input.AgentId || AgentId != null && AgentId.Equals(input.AgentId)) &&
                   (Address1 == input.Address1 || Address1 != null && Address1.Equals(input.Address1)) &&
                   (Address2 == input.Address2 || Address2 != null && Address2.Equals(input.Address2)) &&
                   (City == input.City || City != null && City.Equals(input.City)) &&
                   (State == input.State || State != null && State.Equals(input.State)) &&
                   (Zip == input.Zip || Zip != null && Zip.Equals(input.Zip)) &&
                   (Notes == input.Notes || Notes != null && Notes.Equals(input.Notes)) &&
                   (Birthday == input.Birthday || Birthday != null && Birthday.Equals(input.Birthday)) &&
                   (Anniversary == input.Anniversary || Anniversary != null && Anniversary.Equals(input.Anniversary));
        }

        /// <summary>
        /// Gets the hash code
        /// </summary>
        /// <returns>Hash code</returns>
        public override int GetHashCode()
        {
            unchecked // Overflow is fine, just wrap
            {
                var hashCode = 41;
                hashCode = hashCode * 59 + ContactId.GetHashCode();
                if (FirstName != null)
                    hashCode = hashCode * 59 + FirstName.GetHashCode();
                if (LastName != null)
                    hashCode = hashCode * 59 + LastName.GetHashCode();
                if (Title != null)
                    hashCode = hashCode * 59 + Title.GetHashCode();
                if (Phone != null)
                    hashCode = hashCode * 59 + Phone.GetHashCode();
                if (MobilePhone != null)
                    hashCode = hashCode * 59 + MobilePhone.GetHashCode();
                if (WorkPhone != null)
                    hashCode = hashCode * 59 + WorkPhone.GetHashCode();
                if (Email != null)
                    hashCode = hashCode * 59 + Email.GetHashCode();
                if (Address1 != null)
                    hashCode = hashCode * 59 + Address1.GetHashCode();
                if (Address2 != null)
                    hashCode = hashCode * 59 + Address2.GetHashCode();
                if (City != null)
                    hashCode = hashCode * 59 + City.GetHashCode();
                if (State != null)
                    hashCode = hashCode * 59 + State.GetHashCode();
                if (Zip != null)
                    hashCode = hashCode * 59 + Zip.GetHashCode();
                if (Notes != null)
                    hashCode = hashCode * 59 + Notes.GetHashCode();
                if (Birthday != null)
                    hashCode = hashCode * 59 + Birthday.GetHashCode();
                if (Anniversary != null)
                    hashCode = hashCode * 59 + Anniversary.GetHashCode();
                return hashCode;
            }
        }

        /// <summary>
        /// To validate all properties of the instance
        /// </summary>
        /// <param name="validationContext">Validation context</param>
        /// <returns>Validation Result</returns>
        IEnumerable<ValidationResult> IValidatableObject.Validate(ValidationContext validationContext)
        {
            yield break;
        }
    }
}