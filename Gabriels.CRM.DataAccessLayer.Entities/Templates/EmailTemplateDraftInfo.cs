using Gabriels.CRM.DataAccessLayer.Entities.Base;
using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.Templates
{
	public class EmailTemplateDraftInfo : IEntity
	{
		public int? IdTemplate { get; set; }
		public int TemplateType { get; set; }
		public string TemplateName { get; set; }
		public string TemplateContent { get; set; }
		public string AdditionalData { get; set; }
		public DateTime? LastSavedDate { get; set; }
	}
}
