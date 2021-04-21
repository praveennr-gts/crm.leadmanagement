using Slapper;

namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class DeletedContactInfo
	{
		[AutoMapper.Id]
		public int IdContact { get; set; }

		public string IdAgent { get; set; }

		public string SharedIdAppUsers { get; set; }

		public string ReSource { get; set; }
	}
}
