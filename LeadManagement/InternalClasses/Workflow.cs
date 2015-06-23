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
        #endregion
        #region Constructor

        public DripMarketingWorkflow(DataRow Record)
        {
            IdDripMarketingWorkflow = Convert.ToInt32(Record["IdDripMarketingWorkflow"]);
            Name = Convert.ToString(Record["Name"]);
            Description = (Record.Table.Columns.Contains("Description")) ? Convert.ToString(Record["Description"]) : "";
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
            IdContacts = new List<int> { Convert.ToInt32(Record["IdContact"]) };
            IdLead = Convert.ToInt32(Record["IdLead"]);
            MaxSequence = (Record.Table.Columns.Contains("MaxSequence")) ? Convert.ToInt32(Record["MaxSequence"]) : -1;
            Sequence = (Record.Table.Columns.Contains("Sequence")) ? Convert.ToInt32(Record["Sequence"]) : -1;
            LeadName = Convert.ToString(Record["LeadName"]);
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
        public int DelayInDays { get; set; }
        public int TaskTime { get; set; }
        public int Email_IdEmailTemplate { get; set; }
        public string CalendarEvent_Title { get; set; }
        public string CalendarEvent_Description { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Completed { get; set; }

        public WorkflowTask(DataRow Record)
        {
            IdDripMarketingWorkflowTask = (Record.Table.Columns.Contains("IdDripMarketingWorkflowTask")) ? Convert.ToInt32(Record["IdDripMarketingWorkflowTask"]) : 0;
            IdDripMarketingWorkflow = (Record.Table.Columns.Contains("IdDripMarketingWorkflow")) ? Convert.ToInt32(Record["IdDripMarketingWorkflow"]) : 0;
            Title = (Record.Table.Columns.Contains("Title")) ? Convert.ToString(Record["Title"]) : "";
            Description = (Record.Table.Columns.Contains("Description")) ? Convert.ToString(Record["Description"]) : ""; 
            Sequence = (Record.Table.Columns.Contains("Sequence")) ? Convert.ToInt32(Record["Sequence"]) : 0;
            TaskType = (Record.Table.Columns.Contains("TaskType")) ? Convert.ToInt32(Record["TaskType"]) : 0;
            DelayInDays = (Record.Table.Columns.Contains("DelayInDays")) ? Convert.ToInt32(Record["DelayInDays"]) : 0;
            Email_IdEmailTemplate = (Record.Table.Columns.Contains("Email_IdEmailTemplate")) ? Convert.ToInt32(Record["Email_IdEmailTemplate"]) : 0;
            CalendarEvent_Title = (Record.Table.Columns.Contains("CalendarEvent_Title")) ? Convert.ToString(Record["CalendarEvent_Title"]) : "";
            CalendarEvent_Description = (Record.Table.Columns.Contains("CalendarEvent_Description")) ? Convert.ToString(Record["CalendarEvent_Description"]) : "";
            Completed = (Record.Table.Columns.Contains("Completed")) ? (Convert.ToString(Record["Completed"])=="Y"?"true":"false" ): "";
            TaskTime = 0;
        }

    }
}
