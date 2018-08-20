using System;
using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Templates
{
	public class TemplateDraftInfo : IEntity
	{
		public int? IdTemplate { get; set; }
		public int TemplateType { get; set; }
		public string TemplateName { get; set; }
		public string TemplateContent { get; set; }
		public string DocumentMetaData { get; set; }
		public DateTime? LastSavedDate { get; set; }
	}
}