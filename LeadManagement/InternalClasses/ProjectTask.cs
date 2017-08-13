using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Web;

namespace Gabriels.CRM.LeadManagement
{
    public class Attachment {
        public string Url { get; set; }
        public string Preview { get; set; }
        public string Name { get; set; }
        public Attachment(string AttachmentUrl, string AttachmentName, string PreviewUrl)
        {
            Url = AttachmentUrl;
            Name = AttachmentName;
            Preview = PreviewUrl;
        }
    }

    public class ProjectTask
    {
        #region Fields and Properties
        public int IdTask { get; set; }
        public int IdTaskType { get; set; }
        public string ProjectTaskType { get; set; }
        public string IdTaskRef { get; set; }
        public string IdParentTaskRef { get; set; }        
        public string Watchers { get; set; }
        public int IdWebsite { get; set; }
        public int IdParentTask { get; set; }
        public string IdAgent { get; set; }
        public string Reporter { get; set; }
        public string ReporterName { get; set; }
        public string IdListing { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int Status { get; set; }
        public string DateCreated { get; set; }
        public string DateUpdated { get; set; }
        public int CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public int UpdatedBy { get; set; }
        public int Assignee { get; set; }
        public string AssigneeName { get; set; }
        public string DueDate { get; set; }
        public string StartDate { get; set; }
        public bool IsAutoCreated { get; set; }
        public int IdSubmission_Final { get; set; }//?
        #endregion
        #region Constructor
        public ProjectTask(DataRow Record)
        {
            IdTask = (!Record.Table.Columns.Contains("IdTask") || Record["IdTask"] is DBNull) ? 0: Convert.ToInt32(Record["IdTask"]);
            IdTaskType = (!Record.Table.Columns.Contains("IdTaskType") || Record["IdTaskType"] is DBNull) ? 0 : Convert.ToInt32(Record["IdTaskType"]);
            ProjectTaskType = (!Record.Table.Columns.Contains("ProjectTaskType") || Record["ProjectTaskType"] is DBNull) ? "" : Convert.ToString(Record["ProjectTaskType"]);
            IdTaskRef = (Record.Table.Columns.Contains("IdTaskRef")) ? Convert.ToString(Record["IdTaskRef"]) : "";
            IdParentTaskRef = (Record.Table.Columns.Contains("IdParentTaskRef")) ? Convert.ToString(Record["IdParentTaskRef"]) : "";
            Watchers = (Record.Table.Columns.Contains("Watchers")) ? Convert.ToString(Record["Watchers"]) : "";
            IdWebsite = (Record.Table.Columns.Contains("IdWebsite")) ? Convert.ToInt32(Record["IdWebsite"]) : 0;
            IdParentTask = (!Record.Table.Columns.Contains("IdParentTask") || Record["IdParentTask"] is DBNull) ?  0 : Convert.ToInt32(Record["IdParentTask"]);
            IdAgent = (Record.Table.Columns.Contains("IdAgent")) ? Convert.ToString(Record["IdAgent"]) : "";
            IdListing = (Record.Table.Columns.Contains("IdListing")) ? Convert.ToString(Record["IdListing"]) : "";
            Title = (Record.Table.Columns.Contains("Title")) ? Convert.ToString(Record["Title"]) : "";
            Description = (Record.Table.Columns.Contains("Description")) ? Convert.ToString(Record["Description"]) : "";
            Status = (Record.Table.Columns.Contains("IdStatus")) ? Convert.ToInt32(Record["IdStatus"]) : 0;
            DateUpdated = (Record.Table.Columns.Contains("DateUpdated")) ? Convert.ToString(Record["DateUpdated"]) : "";
            DateCreated = (Record.Table.Columns.Contains("DateCreated")) ? Convert.ToString(Record["DateCreated"]) : "";
            CreatedBy = (Record.Table.Columns.Contains("CreatedBy")) ? Convert.ToInt32(Record["CreatedBy"]) : 0;
            CreatedByName = (Record.Table.Columns.Contains("CreatedBy_FullName")) ? Convert.ToString(Record["CreatedBy_FullName"]) : "";
            Reporter = (Record.Table.Columns.Contains("Reporter")) ? Convert.ToString(Record["Reporter"]) : "";
            ReporterName = (Record.Table.Columns.Contains("ReporterName")) ? Convert.ToString(Record["ReporterName"]) : "";
            UpdatedBy = (Record.Table.Columns.Contains("UpdatedBy")) ? Convert.ToInt32(Record["UpdatedBy"]) : 0;
            Assignee = (Record.Table.Columns.Contains("Assignee")) ? Convert.ToInt32(Record["Assignee"]) : 0;
            AssigneeName = (Record.Table.Columns.Contains("Assignee_FullName")) ? Convert.ToString(Record["Assignee_FullName"]) : "";
            DueDate = (!Record.Table.Columns.Contains("DueDate") || Record["DueDate"] is DBNull) ? "" : Convert.ToDateTime(Record["DueDate"]).ToShortDateString();
            IdSubmission_Final = (!Record.Table.Columns.Contains("IdSubmission_Final") || Record["IdSubmission_Final"] is DBNull) ? 0 :  Convert.ToInt32(Record["IdSubmission_Final"]) ;
            IsAutoCreated = (Record.Table.Columns.Contains("IsAutoCreated")) ? Convert.ToBoolean(Record["IsAutoCreated"]) : false;

        }
        #endregion
    }
    public class ProjectSubmission {
        #region Fields and Properties
        public int IdSubmission { get; set; }
        public List<Attachment> Attachments { get; set; }
        public string DateUpdated { get; set; }
        public string Comments { get; set; }
        public int CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public bool IsEdited { get; set; }

        #endregion
        #region Constructor
        public ProjectSubmission(DataRow Record)
        {
            IdSubmission = (!Record.Table.Columns.Contains("IdSubmission") || Record["IdSubmission"] is DBNull) ? 0 : Convert.ToInt32(Record["IdSubmission"]);
            Attachments = new List<Attachment>();

            string[]  AttachmentUrl = (Record.Table.Columns.Contains("AttachmentUrl") && !String.IsNullOrEmpty(Convert.ToString(Record["AttachmentUrl"]))) ? Convert.ToString(Record["AttachmentUrl"]).Split(',') : new string[] { };
            string[]  PreviewImageUrl = (Record.Table.Columns.Contains("PreviewImageUrl") && !String.IsNullOrEmpty(Convert.ToString(Record["PreviewImageUrl"]))) ? Convert.ToString(Record["PreviewImageUrl"]).Split(',') : new string[] { };
            string[]  AttachmentName = (Record.Table.Columns.Contains("AttachmentName") && !String.IsNullOrEmpty(Convert.ToString(Record["AttachmentName"]))) ? Convert.ToString(Record["AttachmentName"]).Split(',') : new string[] { };

            for(int i=0; i< AttachmentUrl.Length; i++)
            {
                Attachments.Add(new Attachment(AttachmentUrl[i], AttachmentName[i], PreviewImageUrl[i]));
            }
            DateUpdated = (Record.Table.Columns.Contains("DateUpdated")) ? Convert.ToString(Record["DateUpdated"]) : "";
            Comments = (Record.Table.Columns.Contains("Comments")) ? Convert.ToString(Record["Comments"]) : "";
            CreatedBy = (Record.Table.Columns.Contains("CreatedBy")) ? Convert.ToInt32(Record["CreatedBy"]) : 0;
            CreatedByName = (Record.Table.Columns.Contains("CreatedBy_FullName")) ? Convert.ToString(Record["CreatedBy_FullName"]) : "";
            IsEdited = (Record.Table.Columns.Contains("IsEdited")) ? Convert.ToString(Record["IsEdited"]) =="Y": false;
        }
        #endregion
    }

    public class ProjectAction {
        #region Fields and Properties
        
        public string Name { get; set; }
        public string Action { get; set; }
        public string DisplayName { get; set; }
        public string Icon { get; set; }
        public string Color { get; set; }
        

        #endregion
        #region Constructor
        public ProjectAction(string name, string action, string displayname, string color, string icon)
        {
            Name = name;
            Action = action;
            DisplayName = displayname;
            Color = color;
            Icon = icon;
        }
        #endregion
    }
}