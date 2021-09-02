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
}
