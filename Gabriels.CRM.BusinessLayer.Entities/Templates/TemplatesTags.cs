using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Templates
{
	public class TemplatesTags : IBusinessEntity
	{
		public int IdTemplateTag { get; set; }
		public string Name { get; set; }
	}
}
