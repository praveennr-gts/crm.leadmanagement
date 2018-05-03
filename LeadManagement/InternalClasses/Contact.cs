using System;
using System.Data;
using System.Linq;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.LeadManagement
{
    
    public class Contact:BaseContact
    {
        /// <summary>
        /// User ExtraInfo - serialized js string of all extra info user wants to store
        /// </summary>
        public string ExtraInfo { get; set; }
      
        public Contact(DataRow Record)
            : base(Record)
        {
            ExtraInfo = (Record.Table.Columns.Contains("ExtraInfo")) ? Convert.ToString(Record["ExtraInfo"]) : "[]";
            ExtraInfo = String.IsNullOrEmpty(ExtraInfo) ? "[]" : ExtraInfo;
            
        }
        
        protected Contact():base()
        {
        }
    }
  

    public class BaseContact
    {
        #region Fields And Properties
        /// <summary>
        /// Id Contact
        /// </summary>
        public int IdContact { get; set; }

        public int IdLead { get; set; }

        /// <summary>
        /// IdParentContact
        /// </summary>
        public int IdParentContact { get; set; }

        public string ContactType { get; set; }

        /// <summary>
        /// ParentContactName
        /// </summary>
        public string ParentContactName { get; set; }

        /// <summary>
        /// Id Group 
        /// </summary>
        public int IdContactGroup { get; set; }
        /// <summary>
        /// Contact Group Name
        /// </summary>
        public string ContactGroupName { get; set; }

        /// <summary>
        /// IdWebsite - comes as part of a listing id
        /// </summary>
        public int IdAccount { get; set; }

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
        /// User Email
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// User Name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// User Mobile Phone
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// Tags - coma sep. string
        /// </summary>
        public string Tag { get; set; }

        /// <summary>
        /// Type - Buyer, Seller - different from ContactType (company or contact)
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Consultant
        /// </summary>
        public string Consultant { get; set; }

        /// <summary>
        /// Budget 
        /// </summary>
        public decimal Budget { get; set; }

        /// <summary>
        /// Date Create
        /// </summary>
        public string DateCreated { get; set; }

        /// <summary>
        /// Status of the contact
        /// </summary>
        public bool Active { get; set; }

        /// <summary>
        /// When sending mass email include only contacts / leads who have IdEmailPreference = 1
        /// </summary>
        public int IdEmailPreference { get; set; }


        /// <summary>
        /// ContactFlag - coma sep. string
        /// </summary>
        public string ContactFlag { get; set; }
        #endregion
        public Contact[] ChildContacts { get; set; }

       
       
        /// <summary>
        /// used to instantiate Lead and Contact
        /// </summary>
        /// <param name="Record"></param>
        public BaseContact(DataRow Record)
        {
            try
            {
                IdContact = (Record.Table.Columns.Contains("IdContact")) ? Convert.ToInt32(Record["IdContact"]) : 0;
                IdLead = (Record.Table.Columns.Contains("IdLead")) ? Convert.ToInt32(Record["IdLead"]) : -1;
                IdParentContact = (Record.Table.Columns.Contains("IdParentContact")) ? Convert.ToInt32(Record["IdParentContact"]) : -1;
                ContactType = (IdParentContact != -1) ? (IdParentContact > 0 ? "Contact" : "Company") : "";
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
                Email = (Record.Table.Columns.Contains("Email")) ? Convert.ToString(Record["Email"]) : "";

                //if phone contains at least one digit - otherwise lets set it to empty string
                Phone = (Record.Table.Columns.Contains("Phone")) ? Convert.ToString(Record["Phone"]) : "";

				var timezoneBL = Container.Resolve<ITimeZoneBL>();
				DateCreated = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DateCreated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy") ?? String.Empty;

                Active = (Record.Table.Columns.Contains("Active")) &&
                         (Convert.ToString(Record["Active"]).ToUpper() == "Y" ? true : false);
                Tag = (Record.Table.Columns.Contains("Tag")) ? Convert.ToString(Record["Tag"]).ToUpper() : "";
                ContactFlag = (Record.Table.Columns.Contains("ContactFlag")) ? Convert.ToString(Record["ContactFlag"]) : "";
                if (!String.IsNullOrEmpty(Tag))
                {
                    string[] tags = Tag.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(T => T.Trim()).ToArray();
                    Tag = String.Format(",{0},", String.Join(",", tags));
                }
                Type = (!Record.Table.Columns.Contains("ContactType") || Record["ContactType"] is DBNull) ? null : Convert.ToString(Record["ContactType"]);
                Consultant = (!Record.Table.Columns.Contains("Consultant") || Record["Consultant"] is DBNull) ? null : Convert.ToString(Record["Consultant"]);
                Budget = (!Record.Table.Columns.Contains("Budget") || Record["Budget"] is DBNull) ? 0 : Convert.ToDecimal(Record["Budget"]);

                IdEmailPreference = (Record.Table.Columns.Contains("IdEmailPreference")) ? Convert.ToInt32(Record["IdEmailPreference"]) : 1;
            }
            catch(Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Contact Constructor - DbRecord" + LeadManagementHelper.Serialize(Record.ItemArray)), ex));
            }
        }

        public BaseContact()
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