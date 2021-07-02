using Gabriels.CRM.BusinessLayer.Entities.Templates;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.ModuleContainer;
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

		public string UseTemplateStudio { get; set; }

		public string AdditionalData { get; set; }

		public Template(DataRow record)
		{
			IdEmailTemplate = Convert.ToInt32(record["IdEmailTemplate"]);
			Name = Convert.ToString(record["Name"]);
			DefaultCC = Convert.ToString(record["DefaultCC"]);
			DefaultBCC = Convert.ToString(record["DefaultBCC"]);
			Body = Convert.ToString(record["Body"]);
			Subject = Convert.ToString(record["Subject"]);
			DefaultFrom = (record.Table.Columns.Contains("DefaultFrom")) ? Convert.ToString(record["DefaultFrom"]) : "";
			DefaultFromName = DefaultFrom;
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			DateModified = timezoneBL.ConvertDateTimeToString(
				timezoneBL.ConvertToLocalDateTime(record["DateModified"],
					AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy");
			IsShared = (record.Table.Columns.Contains("IsShared")) ? Convert.ToString(record["IsShared"]) : null;
			UseTemplateStudio = (record.Table.Columns.Contains("UseTemplateStudio"))
				? Convert.ToString(record["UseTemplateStudio"])
				: null;
			PreviewImageUrl = (record.Table.Columns.Contains("PreviewImageUrl"))
				? Convert.ToString(record["PreviewImageUrl"])
				: null;
			AllowUpdate = (record.Table.Columns.Contains("AllowUpdate"))
				? Convert.ToString(record["AllowUpdate"])
				: null;
			IdEmailTemplateType = (record.Table.Columns.Contains("IdEmailTemplateType"))
				? Convert.ToInt32(record["IdEmailTemplateType"])
				: -1;
			IdEmailTemplateGroup = (record.Table.Columns.Contains("IdEmailTemplateGroup"))
				? Convert.ToInt32(record["IdEmailTemplateGroup"])
				: 0;
			ListingSectionList = (record.Table.Columns.Contains("ListingSectionList"))
				? Convert.ToString(record["ListingSectionList"])
				: "";
			AdditionalData = (record.Table.Columns.Contains("AdditionalData"))
				? Convert.ToString(record["AdditionalData"])
				: null;
		}

		public Template(EmailTemplate emailTemplate)
		{
			IdEmailTemplate = emailTemplate.IdEmailTemplate;
			Name = !string.IsNullOrEmpty(emailTemplate.Name) ? emailTemplate.Name : string.Empty;
			DefaultCC = !string.IsNullOrEmpty(emailTemplate.DefaultCC) ? emailTemplate.DefaultCC : string.Empty;
			DefaultBCC = !string.IsNullOrEmpty(emailTemplate.DefaultBCC) ? emailTemplate.DefaultBCC : string.Empty;
			Body = !string.IsNullOrEmpty(emailTemplate.Body) ? emailTemplate.Body : string.Empty;
			Subject = !string.IsNullOrEmpty(emailTemplate.Subject) ? emailTemplate.Subject : string.Empty;
			DefaultFrom = !string.IsNullOrEmpty(emailTemplate.DefaultFrom) ? emailTemplate.DefaultFrom : string.Empty;
			DefaultFromName = DefaultFrom;
			DateModified = emailTemplate.DateModified;
			IsShared = emailTemplate.IsShared ? "True" : "False";
			UseTemplateStudio = emailTemplate.UseTemplateStudio;
			PreviewImageUrl = emailTemplate.PreviewImageUrl;
			AllowUpdate = emailTemplate.AllowUpdate;
			IdEmailTemplateType = emailTemplate.IdEmailTemplateType > 0 ? emailTemplate.IdEmailTemplateType : -1;
			IdEmailTemplateGroup = emailTemplate.IdEmailTemplateGroup;
			ListingSectionList = !string.IsNullOrEmpty(emailTemplate.ListingSectionList)
				? emailTemplate.ListingSectionList
				: string.Empty;
			AdditionalData = emailTemplate.AdditionalData;
		}
	}

	public class EventTemplateAssociation
	{
		public int IdEmailTemplate { get; set; }

		public string Name { get; set; }

		public int IdEventType { get; set; }

		public string Description { get; set; }

		public EventTemplateAssociation()
		{
		}

		public EventTemplateAssociation(DataRow record)
		{
			IdEmailTemplate = record["IdEmailTemplate"] is DBNull ? -1 : Convert.ToInt32(record["IdEmailTemplate"]);
			IdEventType = Convert.ToInt32(record["IdEventType"]);
			Name = Convert.ToString(record["Name"]);
			Description = Convert.ToString(record["Description"]);
		}
	}

	public class TemplateListingSection
	{
		public string Key { get; set; }

		public int Type { get; set; }

		public string Value { get; set; }

		public TemplateListingSection()
		{
		}

		public TemplateListingSection(DataRow record)
		{
			//the db lookup was create later the properties match js object
			Type = Convert.ToInt32(record["IdListingType"]);
			Key = Convert.ToString(record["Name"]);
			Value = Convert.ToString(record["Token"]);
		}
	}
}
