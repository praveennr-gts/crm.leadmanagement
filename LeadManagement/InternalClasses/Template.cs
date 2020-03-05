using System;
using System.Data;
using Gabriels.CRM.BusinessLayer.Entities.Templates;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.ModuleContainer;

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
		public string UseTemplateStudio { get; set; }
		public string AdditionalData { get; set; }

		public Template(DataRow Record)
		{
			IdEmailTemplate = Convert.ToInt32(Record["IdEmailTemplate"]);
			Name = Convert.ToString(Record["Name"]);
			DefaultCC = Convert.ToString(Record["DefaultCC"]);
			DefaultBCC = Convert.ToString(Record["DefaultBCC"]);
			Body = Convert.ToString(Record["Body"]);
			Subject = Convert.ToString(Record["Subject"]);
			DefaultFrom = (Record.Table.Columns.Contains("DefaultFrom")) ? Convert.ToString(Record["DefaultFrom"]) : "";
			DefaultFromName = DefaultFrom;
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			DateModified = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DateModified"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy");
			IsShared = (Record.Table.Columns.Contains("IsShared")) ? Convert.ToString(Record["IsShared"]) : null;
			UseTemplateStudio = (Record.Table.Columns.Contains("UseTemplateStudio")) ? Convert.ToString(Record["UseTemplateStudio"]) : null;
			PreviewImageUrl = (Record.Table.Columns.Contains("PreviewImageUrl")) ? Convert.ToString(Record["PreviewImageUrl"]) : null;
			AllowUpdate = (Record.Table.Columns.Contains("AllowUpdate")) ? Convert.ToString(Record["AllowUpdate"]) : null;
			IdEmailTemplateType = (Record.Table.Columns.Contains("IdEmailTemplateType")) ? Convert.ToInt32(Record["IdEmailTemplateType"]) : -1;
			IdEmailTemplateGroup = (Record.Table.Columns.Contains("IdEmailTemplateGroup")) ? Convert.ToInt32(Record["IdEmailTemplateGroup"]) : 0;
			ListingSectionList = (Record.Table.Columns.Contains("ListingSectionList")) ? Convert.ToString(Record["ListingSectionList"]) : "";
			AdditionalData = (Record.Table.Columns.Contains("AdditionalData")) ? Convert.ToString(Record["AdditionalData"]) : null;
		}

		public Template(EmailTemplate emailTemplate)
		{
			IdEmailTemplate = emailTemplate.IdEmailTemplate;
			Name = !string.IsNullOrEmpty(emailTemplate.Name) ? emailTemplate.Name : string.Empty;
			DefaultCC = !string.IsNullOrEmpty(emailTemplate.DefaultCC) ? emailTemplate.DefaultCC : string.Empty;
			DefaultBCC = !string.IsNullOrEmpty(emailTemplate.DefaultBCC) ? emailTemplate.DefaultBCC : string.Empty;
			Body = !string.IsNullOrEmpty(emailTemplate.Body) ? emailTemplate.Body : string.Empty;
			Subject = !string.IsNullOrEmpty(emailTemplate.Subject) ?  emailTemplate.Subject : string.Empty;
			DefaultFrom = !string.IsNullOrEmpty(emailTemplate.DefaultFrom) ? emailTemplate.DefaultFrom : string.Empty;
			DefaultFromName = DefaultFrom;
			DateModified = emailTemplate.DateModified;
			IsShared = emailTemplate.IsShared ? "True" : "False";
			UseTemplateStudio = emailTemplate.UseTemplateStudio;
			PreviewImageUrl = emailTemplate.PreviewImageUrl;
			AllowUpdate = emailTemplate.AllowUpdate;
			IdEmailTemplateType = emailTemplate.IdEmailTemplateType > 0 ? emailTemplate.IdEmailTemplateType : -1;
			IdEmailTemplateGroup = emailTemplate.IdEmailTemplateGroup;
			ListingSectionList = !string.IsNullOrEmpty(emailTemplate.ListingSectionList) ? emailTemplate.ListingSectionList : string.Empty;
			AdditionalData = emailTemplate.AdditionalData;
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
			IdEmailTemplate = Record["IdEmailTemplate"] is DBNull ? -1 : Convert.ToInt32(Record["IdEmailTemplate"]);
			IdEventType = Convert.ToInt32(Record["IdEventType"]);
			Name = Convert.ToString(Record["Name"]);
			Description = Convert.ToString(Record["Description"]);
		}
		public EventTemplateAssociation()
		{
		}
	}

	public class TemplateListingSection
	{
		public string Key { get; set; }
		public int Type { get; set; }
		public string Value { get; set; }

		public TemplateListingSection(DataRow Record)
		{
			//the db lookup was create later the properties match js object
			Type = Convert.ToInt32(Record["IdListingType"]);
			Key = Convert.ToString(Record["Name"]);
			Value = Convert.ToString(Record["Token"]);
		}
		public TemplateListingSection()
		{
		}
	}
}