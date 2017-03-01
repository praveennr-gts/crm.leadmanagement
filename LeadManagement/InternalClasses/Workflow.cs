using System;
using System.Collections.Generic;
using System.Data;
namespace Gabriels.CRM.LeadManagement
{
    public class DripMarketingWorkflow
    {
        #region Fields and Properties

        public int IdDripMarketingWorkflow { get; set; }
        public string  Name { get; set; }
        public string Description { get; set; }
        public string Duration { get; set; }
        public int CountEmail { get; set; }
        public int CountCalendarEvent { get; set; }
        public int CountActiveRecipient { get; set; }
        public bool Active { get; set; }
        public bool AllowUpdate { get; set; }
        public bool FixedDate { get; set; }
        #endregion
        #region Constructor

        public DripMarketingWorkflow(DataRow Record)
        {
            IdDripMarketingWorkflow = Convert.ToInt32(Record["IdDripMarketingWorkflow"]);
            Duration = (Record.Table.Columns.Contains("Duration"))? Convert.ToString(Record["Duration"]):"";
            CountEmail = (Record.Table.Columns.Contains("CountEmail")) ? Convert.ToInt32(Record["CountEmail"]) : 0;
            CountCalendarEvent = (Record.Table.Columns.Contains("CountCalendarEvent")) ? Convert.ToInt32(Record["CountCalendarEvent"]) : 0;
            CountActiveRecipient = Convert.ToInt32(Record["CountActiveRecipient"]);
            Name = Convert.ToString(Record["Name"]);
            Description = (Record.Table.Columns.Contains("Description")) ? Convert.ToString(Record["Description"]) : "";
            Active = Record.Table.Columns.Contains("Active") && Convert.ToString(Record["Active"])=="Y";
            AllowUpdate = Record.Table.Columns.Contains("AllowUpdate") && Convert.ToString(Record["AllowUpdate"]) == "Y";
            FixedDate = Record.Table.Columns.Contains("FixedDate") && Convert.ToString(Record["FixedDate"]) == "Y";
        }
        
        #endregion
    }

    public class DripMarketingCampaign : Campaign
    {
        #region Fields and Properties

        public int IdDripMarketingWorkflow { get; set; }
        public string  DripMarketingWorkflowName { get; set; }
        public string Description { get; set; }
        public int IdLead { get; set; }
        public string IdListing { get; set; }
        public string LeadName { get; set; }
        public List<int> IdContacts { get; set; }
        public string StartDate { get; set; }
        public int MaxSequence { get; set; }
        public int Sequence { get; set; }


        #endregion
        #region Constructor

        public DripMarketingCampaign(DataRow Record):base(Record, CampaignType.DripMarketing)
        {
            IdDripMarketingWorkflow = (Record.Table.Columns.Contains("IdDripMarketingWorkflow")) ?Convert.ToInt32(Record["IdDripMarketingWorkflow"]):0;
            DripMarketingWorkflowName = Convert.ToString(Record["DripMarketingWorkflowName"]);
            Description = (Record.Table.Columns.Contains("DripMarketingWorkflowDescription")) ? Convert.ToString(Record["DripMarketingWorkflowDescription"]) : "";
            IdContacts = (Record.Table.Columns.Contains("IdContact"))
                             ? new List<int> {Convert.ToInt32(Record["IdContact"])}
                             : new List<int>();
            IdLead = (Record.Table.Columns.Contains("IdLead")) ? Convert.ToInt32(Record["IdLead"]) : 0;
            IdListing = (Record.Table.Columns.Contains("IdListing")) ? Convert.ToString(Record["IdListing"]) : null;
            MaxSequence = (Record.Table.Columns.Contains("MaxSequence")) ? Convert.ToInt32(Record["MaxSequence"]) : -1;
            Sequence = (Record.Table.Columns.Contains("Sequence")) ? Convert.ToInt32(Record["Sequence"]) : -1;
            LeadName = (Record.Table.Columns.Contains("LeadName")) ? Convert.ToString(Record["LeadName"]):"";
            StartDate = (Record.Table.Columns.Contains("StartDate")) ? Convert.ToString(Record["StartDate"]) : "";
        }
        
        #endregion
    }
    public class WorkflowTask
    {
        public int IdDripMarketingWorkflowTask { get; set; }
        public int IdDripMarketingWorkflow { get; set; }
        public int Sequence { get; set; }
        public int TaskType { get; set; }
        public int DelayUnit { get; set; }
        public int DelayValue { get; set; }
        public string Email_Subject { get; set; }
        public string Email_Body { get; set; }
        public string CalendarEvent_Title { get; set; }
        public string CalendarEvent_Description { get; set; }
        public string WorkflowTaskDescription { get; set; }
        public string ScheduledDate { get; set; }
        public string DisplayScheduledDate { get; set; }
        public WorkflowTask(DataRow Record)
            
        {
            IdDripMarketingWorkflowTask = (Record.Table.Columns.Contains("IdDripMarketingWorkflowTask")) ? Convert.ToInt32(Record["IdDripMarketingWorkflowTask"]) : 0;
            IdDripMarketingWorkflow = (Record.Table.Columns.Contains("IdDripMarketingWorkflow")) ? Convert.ToInt32(Record["IdDripMarketingWorkflow"]) : 0;
            Sequence = (Record.Table.Columns.Contains("Sequence")) ? Convert.ToInt32(Record["Sequence"]) : 0;
            TaskType = (Record.Table.Columns.Contains("TaskType")) ? Convert.ToInt32(Record["TaskType"]) : 0;
            DelayUnit = (Record.Table.Columns.Contains("DelayUnit")) ? Convert.ToInt32(Record["DelayUnit"]) : 10;
            DelayValue = (Record.Table.Columns.Contains("DelayValue")) ? Convert.ToInt32(Record["DelayValue"]) : 0;
            ScheduledDate = (Record.Table.Columns.Contains("ScheduledDate")) ? Convert.ToDateTime(Record["ScheduledDate"]).ToShortDateString(): "";
            DisplayScheduledDate = (Record.Table.Columns.Contains("ScheduledDate")) ? Convert.ToDateTime(Record["ScheduledDate"]).ToLongDateString() : "";
            Email_Subject = (Record.Table.Columns.Contains("Email_Subject") && Record["Email_Subject"] != System.DBNull.Value) ? Convert.ToString(Record["Email_Subject"]) : "";
            Email_Body = (Record.Table.Columns.Contains("Email_Body") && Record["Email_Body"] != System.DBNull.Value) ? Convert.ToString(Record["Email_Body"]) : "";
            CalendarEvent_Title = (Record.Table.Columns.Contains("CalendarEvent_Title") && Record["CalendarEvent_Title"] != System.DBNull.Value) ? Convert.ToString(Record["CalendarEvent_Title"]) : "";
            CalendarEvent_Description = (Record.Table.Columns.Contains("CalendarEvent_Description")) ? Convert.ToString(Record["CalendarEvent_Description"]) : "";
            WorkflowTaskDescription = (Record.Table.Columns.Contains("Description")) ? Convert.ToString(Record["Description"]) : "";

        }
    }

    public class DripMarketingCampaignTask
    {
        public int IdDripMarketingWorkflowTask { get; set; }
        public int TaskTime { get; set; }
        public int IdCalendarEvent { get; set; }
        public string Calendar_StartDate { get; set; }
        public string Calendar_EndDate { get; set; }
        public int Calendar_IdEventStatus { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Completed { get; set; }
        public int IdDripEmail { get; set; }
        public string DripEmail_Subject { get; set; }
        public string DripEmail_Body { get; set; }
        public string DripEmail_ScheduledDate { get; set; }
        public string CalendarEvent_Title { get; set; }
        public string CalendarEvent_Description { get; set; }
        public int DripEmail_ProcessStatus { get; set; }
        public bool AllowUpdate { get; set; }
        public int IdDripMarketingWorkflow { get; set; }
        public int Sequence { get; set; }
        public int TaskType { get; set; }
        public int DelayInDays { get; set; }
        public int DelayUnit { get; set; }
        public int DelayValue { get; set; }
        public string ScheduledDate { get; set; }
        public string DisplayScheduledDate { get; set; }
        public DripMarketingCampaignTask(DataRow Record)
        {
            IdDripMarketingWorkflowTask = (Record.Table.Columns.Contains("IdDripMarketingWorkflowTask")) ? Convert.ToInt32(Record["IdDripMarketingWorkflowTask"]) : 0;
            AllowUpdate = (Record.Table.Columns.Contains("AllowUpdate") && Record["AllowUpdate"] != System.DBNull.Value) && Convert.ToString(Record["AllowUpdate"]) == "Y";
            Title = (Record.Table.Columns.Contains("Title")) ? Convert.ToString(Record["Title"]) : "";
            Description = (Record.Table.Columns.Contains("Description")) ? Convert.ToString(Record["Description"]) : ""; 
            Completed = (Record.Table.Columns.Contains("Completed")) ? (Convert.ToString(Record["Completed"])=="Y"?"true":"false" ): "";
            TaskTime = 0;
            IdCalendarEvent = (Record.Table.Columns.Contains("IdCalendarEvent") && Record["IdCalendarEvent"] != System.DBNull.Value ) ? Convert.ToInt32(Record["IdCalendarEvent"]) : 0;
            Calendar_StartDate = (Record.Table.Columns.Contains("Calendar_StartDate") && Record["Calendar_StartDate"] != System.DBNull.Value) ? Convert.ToString(Record["Calendar_StartDate"]) : "";
            Calendar_EndDate = (Record.Table.Columns.Contains("Calendar_EndDate") && Record["Calendar_EndDate"] != System.DBNull.Value) ? Convert.ToString(Record["Calendar_EndDate"]) : "";
            Calendar_IdEventStatus = (Record.Table.Columns.Contains("Calendar_IdEventStatus") && Record["Calendar_IdEventStatus"] != System.DBNull.Value) ? Convert.ToInt32(Record["Calendar_IdEventStatus"]) : 0;
            IdDripEmail = (Record.Table.Columns.Contains("IdDripEmail") && Record["IdDripEmail"] != System.DBNull.Value) ? Convert.ToInt32(Record["IdDripEmail"]) : 0;
            DripEmail_Subject = (Record.Table.Columns.Contains("DripEmail_Subject") && Record["DripEmail_Subject"] != System.DBNull.Value) ? Convert.ToString(Record["DripEmail_Subject"]) : "";
            DripEmail_Body = (Record.Table.Columns.Contains("DripEmail_Body") && Record["DripEmail_Body"] != System.DBNull.Value) ? Convert.ToString(Record["DripEmail_Body"]) : "";
            DripEmail_ScheduledDate = (Record.Table.Columns.Contains("DripEmail_ScheduledDate") && Record["DripEmail_ScheduledDate"] != System.DBNull.Value) ? Convert.ToString(Record["DripEmail_ScheduledDate"]) : "";
            DripEmail_ProcessStatus = (Record.Table.Columns.Contains("DripEmail_ProcessStatus") && Record["DripEmail_ProcessStatus"] != System.DBNull.Value) ? Convert.ToInt32(Record["DripEmail_ProcessStatus"]) : 0;
            IdDripMarketingWorkflowTask = (Record.Table.Columns.Contains("IdDripMarketingWorkflowTask")) ? Convert.ToInt32(Record["IdDripMarketingWorkflowTask"]) : 0;
            //remove
            IdDripMarketingWorkflow = (Record.Table.Columns.Contains("IdDripMarketingWorkflow")) ? Convert.ToInt32(Record["IdDripMarketingWorkflow"]) : 0;
            CalendarEvent_Title = (Record.Table.Columns.Contains("CalendarEvent_Title") && Record["CalendarEvent_Title"] != System.DBNull.Value) ? Convert.ToString(Record["CalendarEvent_Title"]) : "";
            CalendarEvent_Description = (Record.Table.Columns.Contains("CalendarEvent_Description")) ? Convert.ToString(Record["CalendarEvent_Description"]) : "";
            Sequence = (Record.Table.Columns.Contains("Sequence")) ? Convert.ToInt32(Record["Sequence"]) : 0;
            TaskType = (Record.Table.Columns.Contains("TaskType")) ? Convert.ToInt32(Record["TaskType"]) : 0;
            DelayInDays = (Record.Table.Columns.Contains("DelayInDays")) ? Convert.ToInt32(Record["DelayInDays"]) : 0;
            DelayUnit = (Record.Table.Columns.Contains("DelayUnit")) ? Convert.ToInt32(Record["DelayUnit"]) : 10;
            DelayValue = (Record.Table.Columns.Contains("DelayValue")) ? Convert.ToInt32(Record["DelayValue"]) : 0;
            ScheduledDate = (Record.Table.Columns.Contains("ScheduledDate")) ? Convert.ToDateTime(Record["ScheduledDate"]).ToShortDateString() : "";
            DisplayScheduledDate = (Record.Table.Columns.Contains("ScheduledDate")) ? Convert.ToDateTime(Record["ScheduledDate"]).ToLongDateString() : "";

        }

    }
}
