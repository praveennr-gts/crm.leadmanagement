using System;
using System.Data;
using System.Text.RegularExpressions;
using Gabriels.CRM.LeadCore.Exceptions;

namespace Gabriels.CRM.LeadManagement
{
    public class Contact
    {
        /// <summary>
        /// Id Contact
        /// </summary>
        public int IdContact { get; set; }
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
        /// User Work Phone
        /// </summary>
        public string PhoneWork { get; set; }

        /// <summary>
        /// User Phone
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// User Phone
        /// </summary>
        public string City { get; set; }
        /// <summary>
        /// User Phone
        /// </summary>
        public string State { get; set; }
        /// <summary>
        /// User Phone
        /// </summary>
        public string DateCreated { get; set; }

        /// <summary>
        /// Status of the contact
        /// </summary>
        public bool Active { get; set; }


        /// <summary>
        /// used to instantiate Lead and Contact
        /// </summary>
        /// <param name="Record"></param>
        public Contact(DataRow Record)
        {
            try
            {
                IdContact = (Record.Table.Columns.Contains("IdContact")) ? Convert.ToInt32(Record["IdContact"]) : 0;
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
                Phone = (!Regex.IsMatch(Phone, "\\d+")) ? "" : Phone;
                PhoneWork = (Record.Table.Columns.Contains("PhoneWork")) ? Convert.ToString(Record["PhoneWork"]) : "";
                PhoneWork = (!Regex.IsMatch(PhoneWork, "\\d+")) ? "" : PhoneWork;



                Title = (Record.Table.Columns.Contains("Title")) ? Convert.ToString(Record["Title"]) : "";
                City = (Record.Table.Columns.Contains("City")) ? Convert.ToString(Record["City"]) : "";
                State = (Record.Table.Columns.Contains("State")) ? Convert.ToString(Record["State"]) : "";
                DateCreated = (Record.Table.Columns.Contains("DateCreated"))
                                  ? Convert.ToDateTime(Record["DateCreated"]).ToShortDateString()
                                  : "";
                Active = (Record.Table.Columns.Contains("Active")) &&
                         (Convert.ToString(Record["Active"]).ToUpper() == "Y" ? true : false);
            }
            catch(Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Contact Constructor - DbRecord" + LeadManagementHelper.Serialize(Record.ItemArray)), ex));
            }
        }

        public Contact()
        {
        }
    }

}