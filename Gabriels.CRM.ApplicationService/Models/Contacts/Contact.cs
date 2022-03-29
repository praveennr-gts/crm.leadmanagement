using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.Serialization;
using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.ApplicationService.Models.Contacts
{
	/// <summary>
	/// Contact used to synchronize with DE Intranet => Contacts API
	/// </summary>
	[DataContract(Namespace = "", Name = "Contact")]
    public class Contact
    {
        /// <summary>
	    /// Contact's id
	    /// </summary>
	    /// <value>Id</value>
	    [DataMember(Name = "ContactId", EmitDefaultValue = true)]
	    [JsonProperty(PropertyName = "contactId")]
	    public int ContactId { get; set; }



        /// <summary>
        /// Contact's agent email
        /// </summary>
        /// <value>Contact's agent email</value>
        [DataMember(Name = "AgentEmail", EmitDefaultValue = true)]
        [JsonProperty(PropertyName = "agentEmail")]
        public string AgentEmail { get; set; }

        /// <summary>
        /// Contact's agent id
        /// </summary>
        /// <value>Contact's agent id</value>
        [DataMember(Name = "AgentId", EmitDefaultValue = true)]
        [JsonProperty(PropertyName = "agentId")]
        public string AgentId { get; set; }

        [DataMember(Name = "AgentName", EmitDefaultValue = true)]
        [JsonProperty("agentName")]
        public string AgentName { get; set; }

        [DataMember(Name = "CompanyName", EmitDefaultValue = true)]
        [JsonProperty("companyName")]
        public string CompanyName { get; set; }

        [DataMember(Name = "IdCompany", EmitDefaultValue = true)]
        [JsonProperty("idCompany")]
        public int? IdCompany { get; set; }

        [DataMember(Name = "ConsultantName", EmitDefaultValue = true)]
        [JsonProperty("consultant")]
        public string ConsultantName { get; set; }



        /// <summary>
        /// Contact's title
        /// </summary>
        /// <value>Contact's title</value>
        [DataMember(Name = "Title", EmitDefaultValue = true)]
        [JsonProperty(PropertyName = "title")]
        public string Title { get; set; }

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

        [DataMember(Name = "FullName", EmitDefaultValue = true)]
        [JsonProperty("fullName")]
        public string FullName { get; set; }

        [DataMember(Name = "ContactStatus", EmitDefaultValue = true)]
        [JsonProperty("contactStatus")]
        public string ContactStatus { get; set; }



        /// <summary>
        /// Contact's address
        /// </summary>
        /// <value>Contact's address</value>
        [DataMember(Name = "Address1", EmitDefaultValue = true)]
        [JsonProperty(PropertyName = "address1")]
        public string Address1 { get; set; }

        /// <summary>
        /// Contact's address (2)
        /// </summary>
        /// <value>Contact's address (2)</value>
        [DataMember(Name = "Address2", EmitDefaultValue = true)]
        [JsonProperty(PropertyName = "address2")]
        public string Address2 { get; set; }

        /// <summary>
        /// Contact's city
        /// </summary>
        /// <value>Contact's city</value>
        [DataMember(Name = "City", EmitDefaultValue = true)]
        [JsonProperty(PropertyName = "city")]
        public string City { get; set; }

        /// <summary>
        /// Contact's state
        /// </summary>
        /// <value>Contact's state</value>
        [DataMember(Name = "State", EmitDefaultValue = true)]
        [JsonProperty(PropertyName = "state")]
        public string State { get; set; }

        /// <summary>
        /// Contact's zip code
        /// </summary>
        /// <value>Contact's zip code</value>
        [DataMember(Name = "Zip", EmitDefaultValue = true)]
        [JsonProperty(PropertyName = "zip")]
        public string Zip { get; set; }

        [DataMember(Name = "Country", EmitDefaultValue = true)]
        [JsonProperty(PropertyName = "country")]
        public string Country { get; set; }



        /// <summary>
        /// Contact's mobile phone
        /// </summary>
        /// <value>Contact's mobile phone</value>
        [DataMember(Name = "MobilePhone", EmitDefaultValue = true)]
        [JsonProperty(PropertyName = "mobilePhone")]
        public string MobilePhone { get; set; }

        /// <summary>
        /// Contact's primary phone
        /// </summary>
        /// <value>Contact's primary phone</value>
        [DataMember(Name = "Phone", EmitDefaultValue = true)]
        [JsonProperty(PropertyName = "phone")]
        public string Phone { get; set; }

        /// <summary>
        /// Contact's work phone
        /// </summary>
        /// <value>Contact's work phone</value>
        [DataMember(Name = "WorkPhone", EmitDefaultValue = true)]
        [JsonProperty(PropertyName = "workPhone")]
        public string WorkPhone { get; set; }

        /// <summary>
        /// Contact's email
        /// </summary>
        /// <value>Contact's email</value>
        [DataMember(Name = "Email", EmitDefaultValue = true)]
        [JsonProperty(PropertyName = "email")]
        public string Email { get; set; }
        
        /// <summary>
        /// Notes about this contact
        /// </summary>
        /// <value>Notes about this contact</value>
        [DataMember(Name = "ContactNotes", EmitDefaultValue = true)]
        [JsonProperty(PropertyName = "contact-notes")]
        public string ContactNotes { get; set; }

        [DataMember(Name = "ContactNotesDateCreated", EmitDefaultValue = true)]
        [JsonProperty(PropertyName = "contactNotesDateCreated")]
        public string ContactNotesDateCreated { get; set; }



        /// <summary>
        /// Contact's anniversary
        /// </summary>
        /// <value>Contact's anniversary</value>
        [DataMember(Name = "Anniversary", EmitDefaultValue = true)]
        [JsonProperty(PropertyName = "anniversary")]
        public string Anniversary { get; set; }

        /// <summary>
        /// Contact's birthday
        /// </summary>
        /// <value>Contact's birthday</value>
        [DataMember(Name = "Birthday", EmitDefaultValue = true)]
        [JsonProperty(PropertyName = "birthday")]
        public string Birthday { get; set; }

        /// <summary>
        /// Contact's info assigned  date
        /// </summary>
        /// <value>Contact's assigned date</value>
        [DataMember(Name = "DateAssigned", EmitDefaultValue = true)]
        [JsonProperty(PropertyName = "dateAssigned")]
        public string DateAssigned { get; set; }

        /// <summary>
        /// Contact's info created date
        /// </summary>
        /// <value>Contact's created date</value>
        [DataMember(Name = "DateCreated", EmitDefaultValue = true)]
        [JsonProperty(PropertyName = "dateCreated")]
        public string DateCreated { get; set; }

        /// <summary>
        /// Contact's info last modified date
        /// </summary>
        /// <value>Contact's info last modified date</value>
        [DataMember(Name = "DateModified", EmitDefaultValue = true)]
        [JsonProperty(PropertyName = "dateModified")]
        public string DateModified { get; set; }

        /// <summary>
        /// Contact's info last active date
        /// </summary>
        /// <value>Contact's last active date</value>
        [DataMember(Name = "LastActive", EmitDefaultValue = true)]
        [JsonProperty(PropertyName = "lastActive")]
        public string LastActive { get; set; }

        /// <summary>
        /// Contact's info purchase date
        /// </summary>
        /// <value>Contact's purchase date</value>
        [DataMember(Name = "PurchaseDate", EmitDefaultValue = true)]
        [JsonProperty(PropertyName = "purchaseDate")]
        public string PurchaseDate { get; set; }



        [DataMember(Name = "ContactTypes", EmitDefaultValue = true)]
        [JsonProperty("types")]
        public string ContactTypes { get; set; }

        [DataMember(Name = "LeadFlag", EmitDefaultValue = true)]
        [JsonProperty("leadFlag")]
        public string LeadFlag { get; set; }

        [DataMember(Name = "LeadType", EmitDefaultValue = true)]
        [JsonProperty("leadType")]
        public string LeadType { get; set; }

        [DataMember(Name = "OfficeLocation", EmitDefaultValue = true)]
        [JsonProperty("officeLocation")]
        public string OfficeLocation { get; set; }

        [DataMember(Name = "IsSubscribedToEmails", EmitDefaultValue = true)]
        [JsonProperty("isSubscribedToEmails")]
        [DefaultValue(true)]
        public bool? IsSubscribedToEmails { get; set; }

        [DataMember(Name = "SubscribedToEmails", EmitDefaultValue = true)]
        [JsonProperty("subscribedToEmails")]
        public string SubscribedToEmails { get; set; }



		[DataMember(Name = "Addresses", EmitDefaultValue = true)]
		[JsonProperty("addresses")]
		public IEnumerable<Address> Addresses { get; set; }

		[DataMember(Name = "Emails", EmitDefaultValue = true)]
		[JsonProperty("emails")]
		public IEnumerable<ContactEmail> Emails { get; set; }

		[DataMember(Name = "FamilyMembers", EmitDefaultValue = true)]
		[JsonProperty("familyMembers")]
		public IEnumerable<FamilyMember> FamilyMembers { get; set; }

		[DataMember(Name = "Phones", EmitDefaultValue = true)]
		[JsonProperty("phones")]
		public IEnumerable<PhoneContainer> Phones { get; set; }

		[DataMember(Name = "Notes", EmitDefaultValue = true)]
		[JsonProperty("notes")]
		public IEnumerable<ContactNote> Notes { get; set; }

		[DataMember(Name = "Tags", EmitDefaultValue = true)]
        [JsonProperty("tags")]
        //public IEnumerable<string> Tags { get; set; }
        public string Tags { get; set; }



		[DataMember(Name = "ResidentialBuyer", EmitDefaultValue = true)]
		[JsonProperty("residentialBuyer")]
		public ResidentialBuyer ResidentialBuyer { get; set; }

		[DataMember(Name = "CommercialBuyer", EmitDefaultValue = true)]
		[JsonProperty("commercialBuyer")]
		public CommercialBuyer CommercialBuyer { get; set; }

		[DataMember(Name = "Seller", EmitDefaultValue = true)]
		[JsonProperty("seller")]
		public Seller Seller { get; set; }

		[DataMember(Name = "Renter", EmitDefaultValue = true)]
		[JsonProperty("renter")]
		public Renter Renter { get; set; }

		[DataMember(Name = "Landlord", EmitDefaultValue = true)]
		[JsonProperty("landlord")]
		public Landlord Landlord { get; set; }



		#region Extra Details from Database



		[DataMember(Name = "ContactFamilyMembersBirthday", EmitDefaultValue = true)]
        public string ContactFamilyMembersBirthday { get; set; }

        [DataMember(Name = "ContactFamilyMembersEmail", EmitDefaultValue = true)]
        public string ContactFamilyMembersEmail { get; set; }

        [DataMember(Name = "ContactFamilyMembersFirstName", EmitDefaultValue = true)]
        public string ContactFamilyMembersFirstName { get; set; }

        [DataMember(Name = "ContactFamilyMembersLastName", EmitDefaultValue = true)]
        public string ContactFamilyMembersLastName { get; set; }

        [DataMember(Name = "ContactFamilyMembersName", EmitDefaultValue = true)]
        public string ContactFamilyMembersName { get; set; }

        [DataMember(Name = "ContactFamilyMembers_Notes", EmitDefaultValue = true)]
        public string ContactFamilyMembers_Notes { get; set; }

        [DataMember(Name = "ContactFamilyMembersRelationshipType", EmitDefaultValue = true)]
        public string ContactFamilyMembersRelationshipType { get; set; }

        [DataMember(Name = "ContactFamilyMembersFullName", EmitDefaultValue = true)]
        public string ContactFamilyMembersFullName { get; set; }



        [DataMember(Name = "BedroomsResidentialBuyer", EmitDefaultValue = true)]
        public string BedroomsResidentialBuyer { get; set; }

        [DataMember(Name = "BathroomsResidentialBuyer", EmitDefaultValue = true)]
        public string BathroomsResidentialBuyer { get; set; }

        [DataMember(Name = "MinPriceResidentialBuyer", EmitDefaultValue = true)]
        public string MinPriceResidentialBuyer { get; set; }

        [DataMember(Name = "MaxPriceResidentialBuyer", EmitDefaultValue = true)]
        public string MaxPriceResidentialBuyer { get; set; }

        [DataMember(Name = "MinSqFtResidentialBuyer", EmitDefaultValue = true)]
        public string MinSqFtResidentialBuyer { get; set; }

        [DataMember(Name = "MaxSqFtResidentialBuyer", EmitDefaultValue = true)]
        public string MaxSqFtResidentialBuyer { get; set; }

        [DataMember(Name = "BudgetResidentialBuyer", EmitDefaultValue = true)]
        public string BudgetResidentialBuyer { get; set; }

        [DataMember(Name = "LotAcreageResidentialBuyer", EmitDefaultValue = true)]
        public string LotAcreageResidentialBuyer { get; set; }

        [DataMember(Name = "LevelOfInterestResidentialBuyer", EmitDefaultValue = true)]
        public string LevelOfInterestResidentialBuyer { get; set; }

        [DataMember(Name = "IsPrimaryResidenceResidentialBuyer", EmitDefaultValue = true)]
        public string IsPrimaryResidenceResidentialBuyer { get; set; }

        [DataMember(Name = "IsIncomePropertyResidentialBuyer", EmitDefaultValue = true)]
        public string IsIncomePropertyResidentialBuyer { get; set; }

        [DataMember(Name = "IsDoormanRequiredResidentialBuyer", EmitDefaultValue = true)]
        public string IsDoormanRequiredResidentialBuyer { get; set; }

        [DataMember(Name = "PetsAllowedResidentialBuyer", EmitDefaultValue = true)]
        public string PetsAllowedResidentialBuyer { get; set; }

        [DataMember(Name = "IsCurrentlyRentingResidentialBuyer", EmitDefaultValue = true)]
        public string IsCurrentlyRentingResidentialBuyer { get; set; }

        [DataMember(Name = "LifeStylesResidentialBuyer", EmitDefaultValue = true)]
        public string LifeStylesResidentialBuyer { get; set; }

        [DataMember(Name = "ChannelResidentialBuyer", EmitDefaultValue = true)]
        public string ChannelResidentialBuyer { get; set; }

        [DataMember(Name = "PropertyTypesResidentialBuyer", EmitDefaultValue = true)]
        public string PropertyTypesResidentialBuyer { get; set; }

        [DataMember(Name = "LocationsResidentialBuyer", EmitDefaultValue = true)]
        public string LocationsResidentialBuyer { get; set; }

        [DataMember(Name = "ListingsResidentialBuyer", EmitDefaultValue = true)]
        public string ListingsResidentialBuyer { get; set; }

        [DataMember(Name = "PropertyPurposeResidentialBuyer", EmitDefaultValue = true)]
        public string PropertyPurposeResidentialBuyer { get; set; }



        [DataMember(Name = "MinPriceCommercialBuyer", EmitDefaultValue = true)]
        public string MinPriceCommercialBuyer { get; set; }

        [DataMember(Name = "MaxPriceCommercialBuyer", EmitDefaultValue = true)]
        public string MaxPriceCommercialBuyer { get; set; }

        [DataMember(Name = "BudgetCommercialBuyer", EmitDefaultValue = true)]
        public string BudgetCommercialBuyer { get; set; }

        [DataMember(Name = "MinSqFtCommercialBuyer", EmitDefaultValue = true)]
        public string MinSqFtCommercialBuyer { get; set; }

        [DataMember(Name = "MaxSqFtCommercialBuyer", EmitDefaultValue = true)]
        public string MaxSqFtCommercialBuyer { get; set; }

        [DataMember(Name = "MinCeilingHeightCommercialBuyer", EmitDefaultValue = true)]
        public string MinCeilingHeightCommercialBuyer { get; set; }

        [DataMember(Name = "MaxCeilingHeightCommercialBuyer", EmitDefaultValue = true)]
        public string MaxCeilingHeightCommercialBuyer { get; set; }

        [DataMember(Name = "MinCapRateCommercialBuyer", EmitDefaultValue = true)]
        public string MinCapRateCommercialBuyer { get; set; }

        [DataMember(Name = "MaxCapRateCommercialBuyer", EmitDefaultValue = true)]
        public string MaxCapRateCommercialBuyer { get; set; }

        [DataMember(Name = "MinPercentageOfOfficeCommercialBuyer", EmitDefaultValue = true)]
        public string MinPercentageOfOfficeCommercialBuyer { get; set; }

        [DataMember(Name = "MaxPercentageOfOfficeCommercialBuyer", EmitDefaultValue = true)]
        public string MaxPercentageOfOfficeCommercialBuyer { get; set; }

        [DataMember(Name = "HasLoadingDockCommercialBuyer", EmitDefaultValue = true)]
        public string HasLoadingDockCommercialBuyer { get; set; }

        [DataMember(Name = "CustomerTypesCommercialBuyer", EmitDefaultValue = true)]
        public string CustomerTypesCommercialBuyer { get; set; }

        [DataMember(Name = "PropertyDescriptionTypesCommercialBuyer", EmitDefaultValue = true)]
        public string PropertyDescriptionTypesCommercialBuyer { get; set; }



        [DataMember(Name = "LevelOfInterestSeller", EmitDefaultValue = true)]
        public string LevelOfInterestSeller { get; set; }

        [DataMember(Name = "IdListingSeller", EmitDefaultValue = true)]
        public string IdListingSeller { get; set; }

        [DataMember(Name = "Address1Seller", EmitDefaultValue = true)]
        public string Address1Seller { get; set; }

        [DataMember(Name = "Address2Seller", EmitDefaultValue = true)]
        public string Address2Seller { get; set; }

        [DataMember(Name = "CountrySeller", EmitDefaultValue = true)]
        public string CountrySeller { get; set; }

        [DataMember(Name = "StateSeller", EmitDefaultValue = true)]
        public string StateSeller { get; set; }

        [DataMember(Name = "CitySeller", EmitDefaultValue = true)]
        public string CitySeller { get; set; }

        [DataMember(Name = "ZipSeller", EmitDefaultValue = true)]
        public string ZipSeller { get; set; }

        [DataMember(Name = "BedroomsSeller", EmitDefaultValue = true)]
        public string BedroomsSeller { get; set; }

        [DataMember(Name = "BathroomsSeller", EmitDefaultValue = true)]
        public string BathroomsSeller { get; set; }

        [DataMember(Name = "MinPriceSeller", EmitDefaultValue = true)]
        public string MinPriceSeller { get; set; }

        [DataMember(Name = "MaxPriceSeller", EmitDefaultValue = true)]
        public string MaxPriceSeller { get; set; }



        [DataMember(Name = "BudgetRenter", EmitDefaultValue = true)]
        public string BudgetRenter { get; set; }

        [DataMember(Name = "LevelOfInterestRenter", EmitDefaultValue = true)]
        public string LevelOfInterestRenter { get; set; }

        [DataMember(Name = "IdListingRenter", EmitDefaultValue = true)]
        public string IdListingRenter { get; set; }

        [DataMember(Name = "Address1Renter", EmitDefaultValue = true)]
        public string Address1Renter { get; set; }

        [DataMember(Name = "Address2Renter", EmitDefaultValue = true)]
        public string Address2Renter { get; set; }

        [DataMember(Name = "CountryRenter", EmitDefaultValue = true)]
        public string CountryRenter { get; set; }

        [DataMember(Name = "StateRenter", EmitDefaultValue = true)]
        public string StateRenter { get; set; }

        [DataMember(Name = "CityRenter", EmitDefaultValue = true)]
        public string CityRenter { get; set; }

        [DataMember(Name = "ZipRenter", EmitDefaultValue = true)]
        public string ZipRenter { get; set; }

        [DataMember(Name = "BedroomsRenter", EmitDefaultValue = true)]
        public string BedroomsRenter { get; set; }

        [DataMember(Name = "BathroomsRenter", EmitDefaultValue = true)]
        public string BathroomsRenter { get; set; }

        [DataMember(Name = "MinPriceRenter", EmitDefaultValue = true)]
        public string MinPriceRenter { get; set; }

        [DataMember(Name = "MaxPriceRenter", EmitDefaultValue = true)]
        public string MaxPriceRenter { get; set; }



        [DataMember(Name = "Landlord_LevelOfInterestLandlord", EmitDefaultValue = true)]
        public string Landlord_LevelOfInterestLandlord { get; set; }

        [DataMember(Name = "IdListingLandlord", EmitDefaultValue = true)]
        public string IdListingLandlord { get; set; }

        [DataMember(Name = "Address1Landlord", EmitDefaultValue = true)]
        public string Address1Landlord { get; set; }

        [DataMember(Name = "Address2Landlord", EmitDefaultValue = true)]
        public string Address2Landlord { get; set; }

        [DataMember(Name = "CountryLandlord", EmitDefaultValue = true)]
        public string CountryLandlord { get; set; }

        [DataMember(Name = "StateLandlord", EmitDefaultValue = true)]
        public string StateLandlord { get; set; }

        [DataMember(Name = "CityLandlord", EmitDefaultValue = true)]
        public string CityLandlord { get; set; }

        [DataMember(Name = "ZipLandlord", EmitDefaultValue = true)]
        public string ZipLandlord { get; set; }

        [DataMember(Name = "BedroomsLandlord", EmitDefaultValue = true)]
        public string BedroomsLandlord { get; set; }

        [DataMember(Name = "BathroomsLandlord", EmitDefaultValue = true)]
        public string BathroomsLandlord { get; set; }

        [DataMember(Name = "MinPriceLandlord", EmitDefaultValue = true)]
        public string MinPriceLandlord { get; set; }

        [DataMember(Name = "MaxPriceLandlord", EmitDefaultValue = true)]
        public string MaxPriceLandlord { get; set; }



        [DataMember(Name = "Inquired_Listing", EmitDefaultValue = true)]
        public string Inquired_Listing { get; set; }



        [DataMember(Name = "ContactInquiredDate", EmitDefaultValue = true)]
        public string ContactInquiredDate { get; set; }

        [DataMember(Name = "ContactInquiredMessage", EmitDefaultValue = true)]
        public string ContactInquiredMessage { get; set; }



        [DataMember(Name = "ContactSavedListingIds", EmitDefaultValue = true)]
        public string ContactSavedListingIds { get; set; }

        [DataMember(Name = "ContactSavedListingsTitle", EmitDefaultValue = true)]
        public string ContactSavedListingsTitle { get; set; }

        [DataMember(Name = "ContactSavedSearches", EmitDefaultValue = true)]
        public string ContactSavedSearches { get; set; }

        [DataMember(Name = "ContactSavedSearchesTitle", EmitDefaultValue = true)]
        public string ContactSavedSearchesTitle { get; set; }



        [DataMember(Name = "ContactViewedListingIds", EmitDefaultValue = true)]
        public string ContactViewedListingIds { get; set; }

        [DataMember(Name = "ContactViewedListingsTitle", EmitDefaultValue = true)]
        public string ContactViewedListingsTitle { get; set; }



        [DataMember(Name = "ContactWebsiteAlertEnabled", EmitDefaultValue = true)] 
        public string ContactWebsiteAlertEnabled { get; set; }



        #endregion Extra Details from Database



        /// <summary>
        /// Constructor with no parameters used for Mapper
        /// </summary>
        public Contact()
        {
	        Addresses = new List<Address>();
	        Emails = new List<ContactEmail>();
	        FamilyMembers = new List<FamilyMember>();
	        Phones = new List<PhoneContainer>();
	        Notes = new List<ContactNote>();
            //Tags = new List<string>();

            ResidentialBuyer = new ResidentialBuyer
            {
	            Listings = new List<Address>(),
	            LifeStyles = new List<string>(),
	            Locations = new List<string>(),
	            PropertyTypes = new List<string>()
            };

            CommercialBuyer = new CommercialBuyer
            {
	            CustomerTypes = new List<string>(), 
	            PropertyDescriptionTypes = new List<string>()
            };

            Seller = new Seller();
            Renter = new Renter();
            Landlord = new Landlord();
        }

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
        /// <param name="contactNotes">notes.</param>
        /// <param name="birthday"></param>
        /// <param name="anniversary"></param>
        public Contact(int contactId, string firstName, string lastName, string title, string phone,
            string mobilePhone, string workPhone, string email, string agentEmail, string agentId, string address1,
            string address2, string city, string state, string zip, string contactNotes, string birthday, string anniversary)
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
            ContactNotes = contactNotes;
            Birthday = birthday;
            Anniversary = anniversary;
        }
    }
}
