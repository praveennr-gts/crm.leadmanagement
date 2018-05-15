using System;
using System.Collections.Generic;
using System.Data;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.ModuleContainer;


namespace Gabriels.CRM.LeadManagement
{
    
    
    public class Attachment {
        public int Id { get; set; }
        public string Url { get; set; }
        public string Preview { get; set; }
        public string Name { get; set; }
        public Attachment(int IdAttachement, string AttachmentUrl, string AttachmentName, string PreviewUrl)
        {
            Id = IdAttachement;
            Url = AttachmentUrl;
            Name = AttachmentName;
            Preview = PreviewUrl;
        }
        public Attachment(DataRow Record)
        {
            Id = (!Record.Table.Columns.Contains("IdAttachment") || Record["IdAttachment"] is DBNull) ? 0 : Convert.ToInt32(Record["IdAttachment"]);
            Url = (!Record.Table.Columns.Contains("FileUrl") || Record["FileUrl"] is DBNull) ? "" : Convert.ToString(Record["FileUrl"]);
            Name = (!Record.Table.Columns.Contains("FileName") || Record["FileName"] is DBNull) ? "" : Convert.ToString(Record["FileName"]);
            Preview = (!Record.Table.Columns.Contains("PreviewImageUrl") || Record["PreviewImageUrl"] is DBNull) ? "" : Convert.ToString(Record["PreviewImageUrl"]); 
            //if name is empty use last part of url 
            if(String.IsNullOrEmpty(Name))
            {
                Uri uri = new Uri(Url);
                Name = System.IO.Path.GetFileName(uri.LocalPath);
            }
        }
    }
    public class ProjectTask
    {
        #region Fields and Properties
        public int IdTask { get; set; }
        public int IdTaskType { get; set; }
		public int IdTaskTypeGroup { get; set; }


		public string IdTaskRef { get; set; }
        public string IdParentTaskRef { get; set; }        
        public string Watchers { get; set; }
        public int IdWebsite { get; set; }
        public int IdParentTask { get; set; }
        public string IdAgent { get; set; }
        public int? Reporter { get; set; }
        public string ReporterName { get; set; }
        public string IdListing { get; set; }
        public string Address { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Notes { get; set; }
        public int Status { get; set; }
        public string StatusName { get; set; }
        public string DateCreated { get; set; }
        public string DateUpdated { get; set; }
        public int CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public string OfficeName { get; set; }
        public int UpdatedBy { get; set; }
        public int? Assignee { get; set; }
        public string AssigneeName { get; set; }


        public string DueDate { get; set; }
        public string StartDate { get; set; }

        public bool IsAutoCreated { get; set; }
        public int IdSubmission_Final { get; set; }//?

        public int IdType { get; set; }
        public string Type { get; set; }
        public string Category { get; set; }
        public string ProjectTaskType { get; set; }

        public int Logged { get; set; }
        public bool Active { get; set; }
		public bool IsClosed { get; set; }


        public string Subject { get; set; }
        public string Recipients { get; set; }
        public string BCCAddress { get; set; }
        
        #endregion
        #region Constructor
        public ProjectTask() {

        }

        public ProjectTask(DataRow Record)
        {
            IdTask = (!Record.Table.Columns.Contains("IdTask") || Record["IdTask"] is DBNull) ? 0: Convert.ToInt32(Record["IdTask"]);
            IdTaskType = (!Record.Table.Columns.Contains("IdTaskType") || Record["IdTaskType"] is DBNull) ? 0 : Convert.ToInt32(Record["IdTaskType"]);
			IdTaskTypeGroup = (!Record.Table.Columns.Contains("IdTaskTypeGroup") || Record["IdTaskTypeGroup"] is DBNull) ? 0 : Convert.ToInt32(Record["IdTaskTypeGroup"]);
			IdType = (!Record.Table.Columns.Contains("IdType") || Record["IdType"] is DBNull) ? 0 :  Convert.ToInt32(Record["IdType"]);
            Type = (!Record.Table.Columns.Contains("Type") || Record["Type"] is DBNull) ? "" : Convert.ToString(Record["IdType"]);
            Category = (!Record.Table.Columns.Contains("Category") || Record["Category"] is DBNull) ? "" : Convert.ToString(Record["Category"]);
            ProjectTaskType = (!Record.Table.Columns.Contains("ProjectTaskType") || Record["ProjectTaskType"] is DBNull) ? "" : Convert.ToString(Record["ProjectTaskType"]);
            IdTaskRef = (Record.Table.Columns.Contains("IdTaskRef")) ? Convert.ToString(Record["IdTaskRef"]) : "";
            IdParentTaskRef = (Record.Table.Columns.Contains("IdParentTaskRef")) ? Convert.ToString(Record["IdParentTaskRef"]) : "";
            Watchers = (Record.Table.Columns.Contains("Watchers")) ? Convert.ToString(Record["Watchers"]) : "";
            IdWebsite = (Record.Table.Columns.Contains("IdWebsite")) ? Convert.ToInt32(Record["IdWebsite"]) : 0;
            IdParentTask = (!Record.Table.Columns.Contains("IdParentTask") || Record["IdParentTask"] is DBNull) ?  0 : Convert.ToInt32(Record["IdParentTask"]);
            //ae
            IdAgent = (Record.Table.Columns.Contains("IdAgent")) ? Convert.ToString(Record["IdAgent"]) : "";
			var timezoneBL = Container.Resolve<ITimeZoneBL>();			
            if (IdTaskType == 2)
            {
				DueDate = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DueDate"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "MM/dd/yyyy hh:mm tt") ?? String.Empty;
				StartDate = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["StartDate"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "MM/dd/yyyy hh:mm tt") ?? String.Empty;

            }else
            {
				DueDate = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DueDate"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "MM/dd/yyyy") ?? String.Empty;
                StartDate = "";

            }

            IdListing = (Record.Table.Columns.Contains("IdListing")) ? Convert.ToString(Record["IdListing"]) : "";
            Address = (!Record.Table.Columns.Contains("Address") || Record["Address"] is DBNull) ? "" : Convert.ToString(Record["Address"]);
            Title = (Record.Table.Columns.Contains("Title")) ? Convert.ToString(Record["Title"]) : "";
            Description = (Record.Table.Columns.Contains("Description")) ? Convert.ToString(Record["Description"]) : "";
			Status = (Record.Table.Columns.Contains("IdStatus")) ? Convert.ToInt32(Record["IdStatus"] is DBNull ? 0 : Record["IdStatus"]) : 0;
            StatusName = (!Record.Table.Columns.Contains("StatusName") || Record["StatusName"] is DBNull) ? "" : Convert.ToString(Record["StatusName"]);
			DateUpdated = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DateUpdated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "MM/dd/yyyy hh:mm tt") ?? String.Empty;
			DateCreated = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DateCreated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "MM/dd/yyyy hh:mm tt") ?? String.Empty;
            CreatedBy = (Record.Table.Columns.Contains("CreatedBy")) ? Convert.ToInt32(Record["CreatedBy"]) : 0;
            CreatedByName = (Record.Table.Columns.Contains("CreatedBy_FullName")) ? Convert.ToString(Record["CreatedBy_FullName"]) : "";
            OfficeName = (Record.Table.Columns.Contains("OfficeName")) ? Convert.ToString(Record["OfficeName"]) : "";
            Reporter = (Record.Table.Columns.Contains("Reporter")) ? (int?) Convert.ToInt32(Record["Reporter"]) : null;
            ReporterName = (Record.Table.Columns.Contains("ReporterName")) ? Convert.ToString(Record["ReporterName"]) : "";
            UpdatedBy = (Record.Table.Columns.Contains("UpdatedBy")) ? Convert.ToInt32(Record["UpdatedBy"]) : 0;
            //Assignee = (!Record.Table.Columns.Contains("Assignee") || Record["Assignee"] is DBNull ) ? 0: Convert.ToInt32(Record["Assignee"]);
            Assignee = (!Record.Table.Columns.Contains("Assignee") || Record["Assignee"] is DBNull) ? null : (int?)Convert.ToInt32(Record["Assignee"]);
            AssigneeName = (!Record.Table.Columns.Contains("Assignee_FullName") || Record["Assignee_FullName"] is DBNull) ? "" : Convert.ToString(Record["Assignee_FullName"]);
            
            IsAutoCreated = (Record.Table.Columns.Contains("IsAutoCreated")) ? Convert.ToBoolean(Record["IsAutoCreated"]) : false;

            Logged = !Record.Table.Columns.Contains("Logged") || Record["Logged"] is DBNull ? 0 : Convert.ToInt32(Record["Logged"]);
            Active = !Record.Table.Columns.Contains("Active") || Record["Active"] is DBNull || (Convert.ToInt32(Record["Active"])==1);
			IsClosed = !Record.Table.Columns.Contains("IsClosed") || Record["IsClosed"] is DBNull || (Convert.ToInt32(Record["IsClosed"]) == 1);

            
            Subject = (Record.Table.Columns.Contains("Subject")) ? Convert.ToString(Record["Subject"]) : "";
            Recipients = (Record.Table.Columns.Contains("Recipients")) ? Convert.ToString(Record["Recipients"]) : "";
            BCCAddress = (Record.Table.Columns.Contains("BCCAddress")) ? Convert.ToString(Record["BCCAddress"]) : "";
        }

        #endregion
    }
    public class ProjectSubmission {
        #region Fields and Properties
        public int IdSubmission { get; set; }
        public List<Attachment> Attachments { get; set; }
        public string DateUpdated { get; set; }
		public string DisplayDate { get; set; }
        public string Comments { get; set; }
        public int CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public bool IsEdited { get; set; }
        public bool AllowDelete { get; set; }
        #endregion
        #region Constructor
        public ProjectSubmission(DataRow Record)
        {
            IdSubmission = (!Record.Table.Columns.Contains("IdSubmission") || Record["IdSubmission"] is DBNull) ? 0 : Convert.ToInt32(Record["IdSubmission"]);
            AllowDelete = (!Record.Table.Columns.Contains("AllowDelete") || Record["AllowDelete"] is DBNull) ? false : Convert.ToInt32(Record["AllowDelete"])==1;
            Attachments = new List<Attachment>();
            
            string[]  AttachmentUrl = (Record.Table.Columns.Contains("AttachmentUrl") && !String.IsNullOrEmpty(Convert.ToString(Record["AttachmentUrl"]))) ? Convert.ToString(Record["AttachmentUrl"]).Split(',') : new string[] { };
            string[]  PreviewImageUrl = (Record.Table.Columns.Contains("PreviewImageUrl") && !String.IsNullOrEmpty(Convert.ToString(Record["PreviewImageUrl"]))) ? Convert.ToString(Record["PreviewImageUrl"]).Split(',') : new string[AttachmentUrl.Length] ;
            string[] IdAttachments = (Record.Table.Columns.Contains("IdAttachments") && !String.IsNullOrEmpty(Convert.ToString(Record["IdAttachments"]))) ? Convert.ToString(Record["IdAttachments"]).Split(',') : new string[] { };
            var  AttachmentName = (Record.Table.Columns.Contains("AttachmentName") && !String.IsNullOrEmpty(Convert.ToString(Record["AttachmentName"]))) ? Convert.ToString(Record["AttachmentName"]).Split(',') : new string[AttachmentUrl.Length] ;

            for (int i=0; i< AttachmentUrl.Length; i++)
            {
                Attachments.Add(new Attachment(Convert.ToInt16(IdAttachments[i]), AttachmentUrl[i], AttachmentName[i], PreviewImageUrl[i]));
            }
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			DateUpdated = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DateUpdated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy h:mm:ss tt") ?? String.Empty;
			DisplayDate = !String.IsNullOrEmpty(DateUpdated) 
							? DateUpdated
							: timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DateCreated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy h:mm:ss tt") ?? String.Empty;
            Comments = (Record.Table.Columns.Contains("Comments")) ? Convert.ToString(Record["Comments"]) : "";
            CreatedBy = (Record.Table.Columns.Contains("CreatedBy")) ? Convert.ToInt32(Record["CreatedBy"]) : 0;
            CreatedByName = (Record.Table.Columns.Contains("CreatedBy_FullName")) ? Convert.ToString(Record["CreatedBy_FullName"]) : "";
            IsEdited = (Record.Table.Columns.Contains("IsEdited")) ? Convert.ToString(Record["IsEdited"]) =="Y": false;
        }
        #endregion
    }
    public class TaskTransition {
        #region Fields and Properties
        public int IdTransition { get; set; }
        
        public string Action { get; set; }
        public string MetaInformation { get; set; }
        public string Name { get; set; }       
        

        #endregion
        #region Constructor
        //we will probably not use this constructor - just empty one.
        public TaskTransition(int idtransition, string name, string action, string metainformation)
        {
            IdTransition = idtransition;            
            Name = name;
            Action = action;
            MetaInformation = metainformation;

        }
        public TaskTransition(DataRow Record) {
            IdTransition = (Record.Table.Columns.Contains("IdTransition")) ? Convert.ToInt32(Record["IdTransition"]) : 0;           
            Name = (Record.Table.Columns.Contains("Name")) ? Convert.ToString(Record["Name"]) : "";
            Action = (Record.Table.Columns.Contains("Action")) ? Convert.ToString(Record["Action"]) : "";
            MetaInformation = (Record.Table.Columns.Contains("MetaInformation")) ? Convert.ToString(Record["MetaInformation"]) : "";           
        }
        #endregion
    }

}