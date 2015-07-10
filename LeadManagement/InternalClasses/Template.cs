using System;
using System.Data;

namespace Gabriels.CRM.LeadManagement
{
    public class Template
    {
        public int IdEmailTemplate { get; set; }
        public string Name { get; set; }
        public string DefaultCC { get; set; }
        public string DefaultBCC { get; set; }
        public string DefaultFromName { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public string DefaultFrom { get; set; }
        public string DateModified { get; set; }
        public string IsShared { get; set; }
        public string AllowUpdate { get; set; }
        public string PreviewImageUrl { get; set; }
        public int IdEmailTemplateType { get; set; }
        public int IdEmailTemplateGroup { get; set; }
        public string ListingSectionList { get; set; }

        public Template(DataRow Record)
        {
            IdEmailTemplate = Convert.ToInt32(Record["IdEmailTemplate"]);
            Name = Convert.ToString(Record["Name"]);
            DefaultCC = Convert.ToString(Record["DefaultCC"]);
            DefaultBCC = Convert.ToString(Record["DefaultBCC"]);
            DefaultFromName = (Record.Table.Columns.Contains("DefaultFromName")) ? Convert.ToString(Record["DefaultFromName"]) : "";

            Body = Convert.ToString(Record["Body"]);
            Subject = Convert.ToString(Record["Subject"]);
            DefaultFrom = (Record.Table.Columns.Contains("DefaultFrom")) ? Convert.ToString(Record["DefaultFrom"]) : "";
            if (!String.IsNullOrEmpty(DefaultFrom) && DefaultFrom.Contains(" <crm@gabriels.net>"))
            {
                DefaultFromName = DefaultFrom.Substring(0, DefaultFrom.IndexOf(" <crm@gabriels.net>"));
            }
            DateModified = Convert.ToString(Record["DateModified"]);
            IsShared = (Record.Table.Columns.Contains("IsShared")) ? Convert.ToString(Record["IsShared"]) : null;
            PreviewImageUrl = (Record.Table.Columns.Contains("PreviewImageUrl")) ? Convert.ToString(Record["PreviewImageUrl"]) : null;
            AllowUpdate = (Record.Table.Columns.Contains("AllowUpdate")) ? Convert.ToString(Record["AllowUpdate"]) : null;
            IdEmailTemplateType = (Record.Table.Columns.Contains("IdEmailTemplateType")) ? Convert.ToInt32(Record["IdEmailTemplateType"]) : -1;
            IdEmailTemplateGroup = (Record.Table.Columns.Contains("IdEmailTemplateGroup")) ? Convert.ToInt32(Record["IdEmailTemplateGroup"]) : 0;
            ListingSectionList = (Record.Table.Columns.Contains("ListingSectionList")) ? Convert.ToString(Record["ListingSectionList"]) : ""; 
        }
      
    }

    public class EventTemplateAssociation
    {
        public int IdEmailTemplate { get; set; }
        public string Name { get; set; }
        public int IdEventType { get; set; }
        public string Description { get; set; }
        public EventTemplateAssociation(DataRow Record)
        {
            IdEmailTemplate = Record["IdEmailTemplate"] is DBNull?-1: Convert.ToInt32(Record["IdEmailTemplate"]);
            IdEventType = Convert.ToInt32(Record["IdEventType"]);
            Name = Convert.ToString(Record["Name"]);
            Description = Convert.ToString(Record["Description"]);
        }
        public EventTemplateAssociation()
        {
        }
    }
}