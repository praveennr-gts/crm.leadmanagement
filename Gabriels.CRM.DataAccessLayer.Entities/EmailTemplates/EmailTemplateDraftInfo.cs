using System;
using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.EmailTemplates
{
	public class EmailTemplateDraftInfo : IEntity
	{
		public int? IdEmailTemplate { get; set; }
		public string TemplateName { get; set; }
		public string TemplateContent { get; set; }
		public DateTime? LastSavedDate { get; set; }
	}
}