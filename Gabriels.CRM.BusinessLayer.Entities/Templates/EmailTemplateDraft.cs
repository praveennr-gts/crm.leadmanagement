using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Templates
{
	public class EmailTemplateDraft : IBusinessEntity
	{
		public int? IdTemplate { get; set; }
		public TemplateType TemplateType { get; set; }
		public string TemplateName { get; set; }
		public string TemplateContent { get; set; }
		public string AdditionalData { get; set; }
		public string LastSavedDate { get; set; }
	}
}
