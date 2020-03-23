using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Templates
{
	public class TemplateShareUser : IBusinessEntity
	{
		public int IdAppUser { get; set; }

		public string Name { get; set; }

		public string IdAgent { get; set; }
	}
}
