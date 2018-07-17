using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.QuickSearch
{
	public class QuickSearchConfigurationInfo : IEntity
	{
		public int IdWebsite { get; set; }
		public string Json { get; set; }
	}
}