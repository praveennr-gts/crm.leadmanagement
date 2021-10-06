using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Templates
{
	public class TemplateListingSectionInfo : IEntity
	{
		public string Name { get; set; }

		public int IdListingType { get; set; }

		public string Token { get; set; }
	}
}
