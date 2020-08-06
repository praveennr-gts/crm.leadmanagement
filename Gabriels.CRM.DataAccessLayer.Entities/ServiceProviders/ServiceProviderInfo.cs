using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.ServiceProviders
{
	public class ServiceProviderInfo : IEntity
	{
		public int IdServiceProvider { get; set; }

		public int IdServiceProviderCategory { get; set; }

		public string Category { get; set; }

		public int IdAppUser { get; set; }

		public string Company { get; set; }

		public string Website { get; set; }

		public string Name { get; set; }

		public string Email { get; set; }

		public string Phone { get; set; }

		public string ExtraInfo { get; set; }

		public string Tag { get; set; }

		public string DateCreated { get; set; }

		public string Active { get; set; }

		public float AverageRating { get; set; }

		public int TotalRating { get; set; }
	}
}
