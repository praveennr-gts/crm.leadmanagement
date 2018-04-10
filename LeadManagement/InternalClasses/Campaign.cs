using System;
using System.Collections.Generic;
using System.Data;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.LeadManagement
{
    public class Campaign
    {
        #region Fields and Properties

        /*
         * 
         * 1. Potential Extension: Click Through Tracking code in campaign email, we will add EmailSentClicked.
         */

        public int Id { get; set; }
        public string Name { get; set; }
        public string DateCreated { get; set; }
        public string CreatedBy { get; set; }
        public string CreatorName { get; set; }
        public CampaignType Type { get; set; }
        public string Active { get; set; }

        public int EmailSent { get; set; }
        public int EmailOpened { get; set; }

        public int EmailClicked { get; set; }
        public int EmailUnsubscribed { get; set; }

        #endregion
        #region Constructor

        
        public Campaign()
        {

        }

        public Campaign(DataRow Record, CampaignType CType)
        {            
            Id = Convert.ToInt32(Record["IdCampaign"]);
            Name = Convert.ToString(Record["CampaignName"]);
            Type = CType;

			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			DateCreated = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DateCreated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy h:mm tt");

			CreatedBy = Convert.ToString(Record["CreatedBy"]);
            CreatorName = (!Record.Table.Columns.Contains("CreatorName") || Record["CreatorName"] is DBNull) ? "": Convert.ToString(Record["CreatorName"]);
            Active = (Record.Table.Columns.Contains("Active")) ? Convert.ToString(Record["Active"]) : "";
            EmailSent = (Record.Table.Columns.Contains("EmailSent")) ? Convert.ToInt32(Record["EmailSent"]) : 0;
            EmailOpened = (Record.Table.Columns.Contains("EmailOpened")) ? Convert.ToInt32(Record["EmailOpened"]) : 0;
            EmailUnsubscribed = (Record.Table.Columns.Contains("EmailUnsubscribed")) ? Convert.ToInt32(Record["EmailUnsubscribed"]) : 0;
            EmailClicked = (Record.Table.Columns.Contains("EmailClicked")) ? Convert.ToInt32(Record["EmailClicked"]) : 0;

        }


        #endregion
    }

   public class CampaignStats
    {
        public int IdContact { get; set; }
        public int IdLead { get; set; }
        public string Name { get; set; }
        public int ValidationStatus { get; set; }
        public string DisplayValidationStatus { get; set; }
        public CampaignStats(DataRow Record)
        {
            IdContact = (Record.Table.Columns.Contains("IdContact")) ? Convert.ToInt32(Record["IdContact"]) : 0;
            IdLead = (Record.Table.Columns.Contains("IdLead")) ? Convert.ToInt32(Record["IdLead"]) : 0;
            Name = (Record.Table.Columns.Contains("Name")) ? Convert.ToString(Record["Name"]) : "";
            ValidationStatus = (Record.Table.Columns.Contains("ValidationStatus")) ? Convert.ToInt32(Record["ValidationStatus"]) : -999;
            DisplayValidationStatus = Enum.GetName(typeof(ValidationStatus), ValidationStatus);
        }
    }
   public class CampaignReciepientGroups
   {
       public int IdCampaign { get; set; }
       public int IdDripEmail { get; set; }
       public string IdStatusGroups { get; set; }
       public string IdLeadTypeGroups { get; set; }
       public string IdContactGroups { get; set; }
       public string IdContacts { get; set; }
       public string IdTagGroups { get; set; }
       public int ProcessStatus { get; set; }
       public string ScheduledDateTime { get; set; }
       public string DateCreated { get; set; }
       public List<KeyValuePair<int, string>> ContactsInfo { get; set; }
       public string CampaignName { get; set; }
       public string CampaignEmailSubject { get; set; }
       public string CampaignPublicAccessToken { get; set; }
       public CampaignReciepientGroups(DataRow Record)
       {
           IdCampaign = (Record.Table.Columns.Contains("IdCampaign")) ? Convert.ToInt32(Record["IdCampaign"]) : 0;
           IdContacts = (Record.Table.Columns.Contains("IdContacts")) ? Convert.ToString(Record["IdContacts"]) : "";
           IdDripEmail = (Record.Table.Columns.Contains("IdDripEmail")) ? Convert.ToInt32(Record["IdDripEmail"]) : 0;
           IdStatusGroups = (Record.Table.Columns.Contains("IdStatusGroups")) ? Convert.ToString(Record["IdStatusGroups"]) : "";
           IdLeadTypeGroups = (Record.Table.Columns.Contains("IdLeadTypeGroups")) ? Convert.ToString(Record["IdLeadTypeGroups"]) : "";
           IdContactGroups = (Record.Table.Columns.Contains("IdContactGroups")) ? Convert.ToString(Record["IdContactGroups"]) : "";
           IdTagGroups = (Record.Table.Columns.Contains("IdTagGroups")) ? Convert.ToString(Record["IdTagGroups"]) : "";
           ProcessStatus = (Record.Table.Columns.Contains("ProcessStatus")) ? Convert.ToInt32(Record["ProcessStatus"]) : 0;

		   var timezoneBL = Container.Resolve<ITimeZoneBL>();
		   ScheduledDateTime = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["ScheduledDateTime"], AuthenticationManager.CurrentUser.UTCOffsetMinutes)) ?? String.Empty;
		   DateCreated = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DateCreated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes)) ?? String.Empty;

           CampaignName = (Record.Table.Columns.Contains("CampaignName")) ? Convert.ToString(Record["CampaignName"]) : "";
           CampaignEmailSubject = (Record.Table.Columns.Contains("CampaignEmailSubject")) ? Convert.ToString(Record["CampaignEmailSubject"]) : "";
           CampaignPublicAccessToken = (Record.Table.Columns.Contains("CampaignPublicAccessToken")) ? Convert.ToString(Record["CampaignPublicAccessToken"]) : "";
           ContactsInfo = new List<KeyValuePair<int, string>>();

       }
       public CampaignReciepientGroups()
       {
           
       }
   }

    public class QueueDripEmailPending
    {
        #region Fields and Properties
        public int IdDripEmail { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }


        #endregion
        #region Constructor


        public QueueDripEmailPending()
        {
            
        }

        public QueueDripEmailPending(DataRow Record)
        {
            Subject = (Record.Table.Columns.Contains("Subject")) ? Convert.ToString(Record["Subject"]) : "";
            Body = (Record.Table.Columns.Contains("Body")) ? Convert.ToString(Record["Body"]) : "";
            IdDripEmail = (Record.Table.Columns.Contains("IdDripEmail")) ? Convert.ToInt32(Record["IdDripEmail"]) : -1;
        }


        #endregion

    }

}