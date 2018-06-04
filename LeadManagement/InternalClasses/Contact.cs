using System;
using System.Data;
using System.Linq;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.ModuleContainer;
using System.Runtime.Serialization;
using System.Collections.Generic;
using System.Web.Script.Serialization;

namespace Gabriels.CRM.LeadManagement
{
    public class ContactPhoneType
    {
        public int IdPhoneType { get; set; }
        public String Name { get; set; }

        public ContactPhoneType() { }
        public ContactPhoneType(DataRow Record)
        {
            IdPhoneType = Convert.ToInt32(Record["IdPhoneType"]);
            Name = Convert.ToString(Record["Name"]);

        }
    }
    public class ContactType
    {
        [ScriptIgnore]
        public string Action { get; set; }

        public int IdContactType { get; set; }
        public String Name { get; set; }
        public bool IsLeadType { get; set; }
        public ContactType() { }
        public ContactType(DataRow Record)
        {
            IdContactType = Convert.ToInt32(Record["IdContactType"]);
            Name = Convert.ToString(Record["Name"]);
            IsLeadType = Convert.ToBoolean(Record["IsLeadType"]);

        }
    }
    public class ContactRelationshipType
    {
        public int IdContactRelationshipType { get; set; }
        public String Name { get; set; }

        public ContactRelationshipType() { }
        public ContactRelationshipType(DataRow Record)
        {
            IdContactRelationshipType = Convert.ToInt32(Record["IdContactRelationshipType"]);
            Name = Convert.ToString(Record["Name"]);

        }
    }
    public class ContactPhone
    {
        [ScriptIgnore]
        public string Action { get; set; }
      
        public int IdContactPhone { get; set; }
        public int IdContact { get; set; }
        public int IdPhoneType { get; set; }
        public string Phone { get; set; }
        public bool Verified { get; set; }
        public bool Primary { get; set; }
        public ContactPhone() { }

        public ContactPhone(string phone)
        {
            Phone = phone;
            Primary = true;
            Verified = false;
        }
        public ContactPhone(DataRow Record)
        {
            IdContactPhone = Convert.ToInt32(Record["IdContactPhone"]);
            IdContact = Convert.ToInt32(Record["IdContact"]);
            IdPhoneType = Convert.ToInt16(Record["IdPhoneType"]);
            Phone = Convert.ToString(Record["Phone"]);
            Verified = Convert.ToBoolean(Record["Verified"]);
            Primary = Convert.ToBoolean(Record["Primary"]);
        }
    }
    public class ContactEmail
    {
        [ScriptIgnore]
        public string Action { get; set; }
        public int IdContactEmail { get; set; }
        public int IdContact { get; set; }
        public string Email { get; set; }
        public bool Verified { get; set; }
        public bool Primary { get; set; }
        public ContactEmail() { }
        public ContactEmail(string email)
        {
            Email = email;
            Primary = true;
            Verified = false;
        }
        public ContactEmail(DataRow Record)
        {
            IdContactEmail = Convert.ToInt32(Record["IdContactEmail"]);
            IdContact = Convert.ToInt32(Record["IdContact"]);
            Email = Convert.ToString(Record["Email"]);
            Verified = Convert.ToBoolean(Record["Verified"]);
            Primary = Convert.ToBoolean(Record["Primary"]);
        }
    }
    public class ContactListingInfo
    {
        [ScriptIgnore]
        public string Action { get; set; }
        public string IdListing { get; set; }
        public string ListingAddress { get; set; }
        public ContactListingInfo() { }
        public ContactListingInfo(DataRow Record)
        {
            IdListing = Convert.ToString(Record["IdListing"]);
            ListingAddress = Convert.ToString(Record["ListingAddress"]);

        }


    }    
    public class ContactCompany
    {
        [ScriptIgnore]
        public string Action { get; set; }
        public int IdCompany { get; set; }
        public String CompanyName { get; set; }
        public int? EmployeeCount { get; set; }

        public ContactCompany() { }

        public ContactCompany(DataRow Record)
        {
            IdCompany = Convert.ToInt32(Record["IdCompany"]);           
            CompanyName = Convert.ToString(Record["Name"]);
            EmployeeCount = Record.Field<int?>("EmployeeCount");
        }
        public ContactCompany(string name, int idCompany=0, int? employeeCount = null)
        {
            IdCompany = idCompany;
            CompanyName = name;
            EmployeeCount = employeeCount;
        }
    }
    public class ContactAddress {
        [ScriptIgnore]
        public string Action { get; set; }

        public int IdContactAddress { get; set; }
        public int IdContact { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public string Country { get; set; }

        public ContactAddress() { }
        public ContactAddress(DataRow Record) {
            IdContactAddress = Convert.ToInt32(Record["IdContactAddress"]);
            IdContact = Convert.ToInt32(Record["IdContact"]);
            Address1 = Record.Field<string>("Address1");
            Address2 = Record.Field<string>("Address2");
            City = Record.Field<string>("City");
            State = Record.Field<string>("State");
            Zip = Record.Field<string>("Zip");
            Country = Convert.ToString(Record["Country"]);
        }
    }    
    public class ContactFamilyMember {
        [ScriptIgnore]
        public string Action { get; set; }
        public int IdContactFamilyMember { get; set; }
        public int IdContact { get; set; }
        public string Name { get; set; }
        public int  IdContactRelationshipType { get; set; }
        public string Birthday { get; set; }
        public string Notes { get; set; }
       

        public ContactFamilyMember() { }
        public ContactFamilyMember(DataRow Record)
        {
            IdContactFamilyMember = Convert.ToInt32(Record["IdContactFamilyMember"]);
            IdContact = Convert.ToInt32(Record["IdContact"]);
            Name = Convert.ToString(Record["Name"]);
            IdContactRelationshipType = Convert.ToInt32(Record["IdContactRelationshipType"]);
            var timezoneBL = Container.Resolve<ITimeZoneBL>();
            Birthday = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["Birthday"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy");
            Notes = Record.Field<string>("Notes");
            
        }
    }

    
    public class Contact {

        #region Fields And Properties
        [ScriptIgnore]
        public string Action { get; set; }
        /// <summary>
        /// Id Contact
        /// </summary>
        public int IdContact { get; set; }

        List<ContactPhone> _phones = new List<ContactPhone>();
        public List<ContactPhone> Phones {
            get {
                return _phones;
            } 
            set {
                _phones = value;
            }
        }

        List<ContactEmail> _emails = new List<ContactEmail>();
        public List<ContactEmail> Emails
        {
            get
            {
                return _emails;
            }
            set
            {
                _emails = value;
            }
        }

        List<ContactAddress> _addresses = new List<ContactAddress>();
        public List<ContactAddress> Addresses
        {
            get
            {
                return _addresses;
            }
            set
            {
                _addresses = value;
            }
        }

        List<ContactListingInfo> _listings = new List<ContactListingInfo>();
        public List<ContactListingInfo> Listings
        {
            get
            {
                return _listings;
            }
            set
            {
                _listings = value;
            }
        }

        List<ContactFamilyMember> _familyMember = new List<ContactFamilyMember>();
        public List<ContactFamilyMember> FamilyMembers
        {
            get
            {
                return _familyMember;
            }
            set
            {
                _familyMember = value;
            }
        }

        List<ContactType> _types = new List<ContactType>();
        public List<ContactType> ContactTypes
        {
            get
            {
                return _types;
            }
            set
            {
                _types = value;
            }
        }

        
        public int IdLead { get; set; }

        /// <summary>
        /// IdParentContact
        /// </summary>
        public int? IdParentContact { get; set; }

        //public string ContactType { get; set; } - this was string displaying if the contact is company or now (idparentcontact > 0)

        /// <summary>
        /// ParentContactName
        /// </summary>
        public string ParentContactName { get; set; }

        /// <summary>
        /// Id Group 
        /// </summary>
        public int? IdContactGroup { get; set; }
        /// <summary>
        /// Contact Group Name
        /// </summary>
        public string ContactGroupName { get; set; }

        /// <summary>
        /// IdWebsite - comes as part of a listing id
        /// </summary>
        public int IdAccount { get; set; }

        /// <summary>
        /// IdCompany - comes as part of a listing id
        /// </summary>
        public ContactCompany Company;
      
        /// <summary>
        /// IdAccountGroup 
        /// </summary>
        public int IdAccountGroup { get; set; }

        /// <summary>
        /// The IdAgent that has to be contacted with the lead
        /// </summary>
        public string IdAgent { get; set; }

        /// <summary>
        /// The IdAgent that has to be contacted with the lead
        /// </summary>
        public string AgentName { get; set; }

        /// <summary>
        /// User Name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Tags - coma sep. string
        /// </summary>
        public string Tag { get; set; }
        
        /// <summary>
        /// Consultant
        /// </summary>
        public string Consultant {  get;set; }
        /// <summary>
        /// Budget
        /// </summary>
        public decimal? Budget { get; set; }

        /// <summary>
        /// Title 
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Type - (company or contact)
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Date Create
        /// </summary>
        public string DateCreated { get; set; }

        /// <summary>
        /// Date Create
        /// </summary>
        public string Birthday { get; set; }

        /// <summary>
        /// Date Create
        /// </summary>
        public string Anniversary { get; set; }

        /// <summary>
        /// Date Create
        /// </summary>
        public string PurchaseDate { get; set; }
        /// <summary>
        /// Date Create
        /// </summary>
        public string PurchaseName { get; set; }

        /// <summary>
        /// Date Create
        /// </summary>
        public int? IdPurchaseType { get; set; }

        /// <summary>
        /// Status of the contact
        /// </summary>
        public bool? Active { get; set; }

       
        /// <summary>
        /// Status of the contact
        /// </summary>
        public bool? SubscribedToEmails { get; set; }

        /// <summary>
        /// User ExtraInfo - serialized js string of all extra info user wants to store
        /// </summary>
        public string ExtraInfo { get; set; }


        /// <summary>
        /// Phone 
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// Phone 
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Notes 
        /// </summary>
        public string Notes { get; set; }

		/// <summary>
		/// Office location
		/// </summary>
		public string OfficeLocation { get; set; }

		/// <summary>
		/// Website URL
		/// </summary>
		public string Website { get; set; }

		#endregion
		public Contact[] ChildContacts { get; set; }

        /// <summary>
        /// used to instantiate Lead and Contact
        /// </summary>
        /// <param name="Record"></param>
        public Contact(DataRow Record)
        {
            try
            {
                var currentUser = AuthenticationManager.CurrentUser; 
                IdContact = (Record.Table.Columns.Contains("IdContact")) ? Convert.ToInt32(Record["IdContact"]) : 0;
                Title = (Record.Table.Columns.Contains("Title"))
                                     ? Convert.ToString(Record["Title"])
                                     : "";

                IdLead = (Record.Table.Columns.Contains("IdLead")) ? Convert.ToInt32(Record["IdLead"]) : -1;
                IdParentContact = Record.Table.Columns.Contains("IdParentContact") ? Record.Field<int?>("IdParentContact"):null;
                //question regarding contacttype
                Type = (IdParentContact != -1) ? (IdParentContact > 0 ? "Contact" : "Company") : "";
                
                ParentContactName = (Record.Table.Columns.Contains("ParentContactName")) ? Convert.ToString(Record["ParentContactName"]) : "";
                IdContactGroup = (Record.Table.Columns.Contains("IdContactGroup"))
                                     ? Convert.ToInt32(Record["IdContactGroup"])
                                     : 0;
                ContactGroupName = (Record.Table.Columns.Contains("ContactGroupName"))
                                     ? Convert.ToString(Record["ContactGroupName"])
                                     : "";
                IdAgent = (Record.Table.Columns.Contains("IdAgent")) ? Convert.ToString(Record["IdAgent"]) : "";
                //the AgentName is set when needed only
                IdAccount = (Record.Table.Columns.Contains("IdAccount")) ? Convert.ToInt32(Record["IdAccount"]) : 0;
                IdAccountGroup = (Record.Table.Columns.Contains("IdAccountGroup"))
                                     ? Convert.ToInt32(Record["IdAccountGroup"])
                                     : 0;

                Name = Convert.ToString(Record["Name"]);
             
                var timezoneBL = Container.Resolve<ITimeZoneBL>();
                DateCreated =
                    timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime((Record.Table.Columns.Contains("DateCreated") ? Record["DateCreated"] : null), currentUser.UTCOffsetMinutes), "M/d/yyyy") ?? String.Empty;

                Birthday = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime((Record.Table.Columns.Contains("Birthday") ? Record["Birthday"] : null), currentUser.UTCOffsetMinutes), "M/d/yyyy") ?? String.Empty;
                Anniversary = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime((Record.Table.Columns.Contains("Anniversary") ? Record["Anniversary"] : null), currentUser.UTCOffsetMinutes), "M/d/yyyy") ?? String.Empty;
                

                IdPurchaseType = Record.Table.Columns.Contains("IdPurchaseType") ? Record.Field<int?>("IdPurchaseType"):null;
				PurchaseDate = Record.Table.Columns.Contains("PurchaseDate") && Record["PurchaseDate"] != DBNull.Value? 
                    timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["PurchaseDate"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy") ?? String.Empty: 
                    String.Empty ;
                    
                PurchaseName = Record.Table.Columns.Contains("PurchaseName") ? Record.Field<string>("PurchaseName"): null;
                
                // for results sets not all will return company details...
                int? idCompany = Record.Table.Columns.Contains("IdCompany") ? Record.Field<int?>("IdCompany"):null;
                string companyName = Record.Table.Columns.Contains("CompanyName") ? Convert.ToString(Record["CompanyName"]) : null;
                int? employeeCount = Record.Table.Columns.Contains("EmployeeCount") ? Record.Field<int?>("EmployeeCount") : null;

                if (idCompany.HasValue && idCompany.Value > 0)
                {
                    Company = new ContactCompany(companyName, idCompany.Value, employeeCount);
                }

                Active = (Record.Table.Columns.Contains("Active")) ? Record.Field<bool?>("Active") : null;

                Tag = (Record.Table.Columns.Contains("Tag")) ? Convert.ToString(Record["Tag"]).ToUpper() : "";
                
                if (!String.IsNullOrEmpty(Tag))
                {
                    string[] tags = Tag.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(T => T.Trim()).ToArray();
                    Tag = String.Format(",{0},", String.Join(",", tags));
                }
                
                Consultant = (!Record.Table.Columns.Contains("Consultant") || Record["Consultant"] is DBNull) ? null : Convert.ToString(Record["Consultant"]);
                Budget = (!Record.Table.Columns.Contains("Budget") || Record["Budget"] is DBNull) ? 0 : Convert.ToDecimal(Record["Budget"]);

				OfficeLocation = (!Record.Table.Columns.Contains("OfficeLocation") || Record["OfficeLocation"] is DBNull) ? "" : Convert.ToString(Record["OfficeLocation"]);
				Website = (!Record.Table.Columns.Contains("Website") || Record["Website"] is DBNull) ? "" : Convert.ToString(Record["Website"]);

				ExtraInfo = (Record.Table.Columns.Contains("ExtraInfo")) ? Convert.ToString(Record["ExtraInfo"]) :null;

                // only for result sets
                Phone = (! Record.Table.Columns.Contains("Phone") || Record["Phone"] is DBNull) ? "": Convert.ToString(Record["Phone"]) ;
                Email = (!Record.Table.Columns.Contains("Email") || Record["Email"] is DBNull) ? "": Convert.ToString(Record["Email"]);
                Notes = (!Record.Table.Columns.Contains("Notes") || Record["Notes"] is DBNull) ? "" : Convert.ToString(Record["Notes"]);
                SubscribedToEmails = (!Record.Table.Columns.Contains("SubscribedToEmails") || Record["SubscribedToEmails"] is DBNull) ? false : Convert.ToBoolean(Record["SubscribedToEmails"]);

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Contact Constructor - DbRecord" + LeadManagementHelper.Serialize(Record.ItemArray)), ex));
            }
        }

        public Contact()
        {
        }
    }

    public class LeadSuggestResult
    {
        #region Fields And Properties
        /// <summary>
        /// IdLead
        /// </summary>
        public int IdLead { get; set; }
        /// <summary>
        /// IdContact
        /// </summary>
        public int IdContact { get; set; }

        /// <summary>
        /// IdAgent
        /// </summary>
        public string IdAgent { get; set; }

        /// <summary>
        /// Name
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Email
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// AgentName
        /// </summary>
        public string AgentName { get; set; }
        #endregion


        /// <summary>
        /// used to instantiate 
        /// </summary>
        /// <param name="Record"></param>
        public LeadSuggestResult(DataRow Record)
        {
            try
            {
                IdLead = (Record.Table.Columns.Contains("IdLead")) ? Convert.ToInt32(Record["IdLead"]) : 0;
                IdContact = (Record.Table.Columns.Contains("IdContact")) ? Convert.ToInt32(Record["IdContact"]) : 0;
                Name = (Record.Table.Columns.Contains("Name")) ? Convert.ToString(Record["Name"]) : "";
                IdAgent = (Record.Table.Columns.Contains("IdAgent")) ? Convert.ToString(Record["IdAgent"]) : "";
                AgentName = (Record.Table.Columns.Contains("AgentName")) ? Convert.ToString(Record["AgentName"]) : "";
                Email = (Record.Table.Columns.Contains("Email")) ? Convert.ToString(Record["Email"]) : "";
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("LeadSuggestResult Constructor - DbRecord" + LeadManagementHelper.Serialize(Record.ItemArray)), ex));
            }
        }

        public LeadSuggestResult()
        {
        }
    }

    public class QuickSearchResult {

        #region Fields And Properties
        /// <summary>
        /// ResultId
        /// </summary>
        public int ResultId { get; set; }
        /// <summary>
        /// ResultType
        /// </summary>
        public string ResultType { get; set; }

        /// <summary>
        /// DisplayHTML
        /// </summary>
        public string DisplayHTML { get; set; }

        /// <summary>
        /// DisplayName
        /// </summary>
        public string DisplayName { get; set; }
        /// <summary>
        /// Link
        /// </summary>
        public string Link { get; set; }

        /// <summary>
        /// LinkTarget
        /// </summary>
        public string LinkTarget { get; set; }

        #endregion

        /// <summary>
        /// used to instantiate 
        /// </summary>
        /// <param name="Record"></param>
        public QuickSearchResult(DataRow Record)
        {
            try
            {
                ResultId = (Record.Table.Columns.Contains("ResultId")) ? Convert.ToInt32(Record["ResultId"]) : 0;
                ResultType = (Record.Table.Columns.Contains("ResultType")) ? Convert.ToString(Record["ResultType"]) : "";
                DisplayHTML = (Record.Table.Columns.Contains("DisplayHTML")) ? Convert.ToString(Record["DisplayHTML"]) : "";
                DisplayName = (Record.Table.Columns.Contains("DisplayName")) ? Convert.ToString(Record["DisplayName"]) : "";
                Link = (Record.Table.Columns.Contains("Link")) ? Convert.ToString(Record["Link"]) : "";
                LinkTarget= (Record.Table.Columns.Contains("LinkTarget")) ? Convert.ToString(Record["LinkTarget"]) : "";
                
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("QuickSearchResult Constructor - DbRecord" + LeadManagementHelper.Serialize(Record.ItemArray)), ex));
            }
        }

        public QuickSearchResult()
        {
        }

    }
}