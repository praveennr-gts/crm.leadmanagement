using System;
using System.Data;
using System.Linq;
using CsvHelper.Configuration;
using Gabriels.CRM.LeadCore.Exceptions;

namespace Gabriels.CRM.LeadManagement
{
    
    //public class BaseContactWrapper
    //{
    //    //idcontact
    //    #region Fields And Properties
        
    //    //public int IdContact { get; set; }
    //    public int a { get; set; }

    //    //public int IdLead { get; set; }
    //    public int b { get; set; }

    //    //public int IdParentContact { get; set; }
    //    public int c { get; set; }

    //    //public string ContactType { get; set; }
    //    public string d { get; set; }

    //    //public string ParentContactName { get; set; }
    //    public string e { get; set; }

    //    //public int IdContactGroup { get; set; }
    //    public int f { get; set; }

    //    //public string ContactGroupName { get; set; }
    //    public string g { get; set; }

    //    //public int IdAccount { get; set; }
    //    public int h { get; set; }

    //    //public int IdAccountGroup { get; set; }
    //    public int i { get; set; }

    //    //public string IdAgent { get; set; }
    //    public string j { get; set; }

    //    //public string AgentName { get; set; }
    //    public string k { get; set; }

    //    //public string Email { get; set; }
    //    public string l { get; set; }

    //    //public string Name { get; set; }
    //    public string m { get; set; }

    //    //public string Phone { get; set; }
    //    public string n { get; set; }

    //    //public string Tag { get; set; }
    //    public string o { get; set; }

    //    //public string DateCreated { get; set; }
    //    public string p { get; set; }

    //    //public bool Active { get; set; }
    //    public bool q { get; set; }

    //    //public int IdEmailPreference { get; set; }
    //    public int r { get; set; }

    //    #endregion

    //}
    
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

        #endregion
        public Contact[] ChildContacts { get; set; }
       

        //public BaseContactWrapper ToWrapper()
        //{
        //    BaseContactWrapper bcw = new BaseContactWrapper();
        //    bcw.a = IdContact;
        //    bcw.b = IdLead;
        //    bcw.c = IdParentContact;
        //    bcw.d = ContactType;
        //    bcw.e = ParentContactName;
        //    bcw.f = IdContactGroup;
        //    bcw.g = ContactGroupName;
        //    bcw.h = IdAccount;
        //    bcw.i = IdAccountGroup;
        //    bcw.j = IdAgent;
        //    bcw.k = AgentName;
        //    bcw.l = Email;
        //    bcw.m = Name;
        //    bcw.n = Phone;
        //    bcw.o = Tag;
        //    bcw.p = DateCreated;
        //    bcw.q = Active;
        //    bcw.r = IdEmailPreference;
        //    return bcw;
        //}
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
                //Phone = (!Regex.IsMatch(Phone, "\\d+")) ? 
                //    "" : (Regex.IsMatch(Regex.Replace(Phone, "[^0-9]", ""), "\\d{10}") ? Convert.ToInt64(Phone).ToString("###-###-####"):Phone);


                DateCreated = (Record.Table.Columns.Contains("DateCreated"))
                                  ? Convert.ToDateTime(Record["DateCreated"]).ToShortDateString()
                                  : "";
                Active = (Record.Table.Columns.Contains("Active")) &&
                         (Convert.ToString(Record["Active"]).ToUpper() == "Y" ? true : false);
                Tag = (Record.Table.Columns.Contains("Tag")) ? Convert.ToString(Record["Tag"]).ToUpper() : "";

                if(!String.IsNullOrEmpty(Tag))
                {
                    string[] tags = Tag.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(T => T.Trim()).ToArray();
                    Tag = String.Format(",{0},", String.Join(",", tags));
                }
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

    
    public class CSVContactInfo
    {
        public String Name { get; set; }
        public String Email { get; set; }
        public String Phone { get; set; }
        public String Tag { get; set; }
        public int Index { get; set; }

        public CSVContactInfo()
        {
            
        }
    }

    public sealed class CSVContactInfoMap : CsvClassMap<CSVContactInfo>
    {
        public CSVContactInfoMap()
        {
            Map(M => M.Name).Name("Name").Default("");
            Map(M => M.Email).Name("Email").Default("");
            Map(M => M.Phone).Name("Phone").Default("");
            Map(M => M.Tag).Name("Tag").Default("");
        }
    }
}