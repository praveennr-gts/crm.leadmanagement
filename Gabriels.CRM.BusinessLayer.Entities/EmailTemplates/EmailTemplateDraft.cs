using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.EmailTemplates
{
	public class EmailTemplateDraft : IBusinessEntity
	{
		public int? IdEmailTemplate { get; set; }
		public string TemplateName { get; set; }
		public string TemplateContent { get; set; }
		public string LastSavedDate { get; set; }
	}
}