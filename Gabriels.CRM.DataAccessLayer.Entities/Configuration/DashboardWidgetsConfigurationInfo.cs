using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Configuration
{
	public class DashboardWidgetsConfigurationInfo : IEntity
	{
		public int IdWebsite { get; set; }
		public string Configuration { get; set; }
	}
}