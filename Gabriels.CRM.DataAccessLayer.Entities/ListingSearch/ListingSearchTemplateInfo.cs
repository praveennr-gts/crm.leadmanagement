using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingSearch
{
	public class ListingSearchTemplateInfo : IEntity
	{
		public int IdTemplate { get; set; }
		public string TemplateName { get; set; }
		public int IdAlertType { get; set; }
	}
}
