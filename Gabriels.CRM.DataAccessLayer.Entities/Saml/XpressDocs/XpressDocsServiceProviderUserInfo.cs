using Gabriels.CRM.DataAccessLayer.Entities.Base;
using Slapper;

namespace Gabriels.CRM.DataAccessLayer.Entities.Saml.XpressDocs
{
	public class XpressDocsServiceProviderUserInfo : IEntity
	{
		[AutoMapper.Id]
		public int IdAppUser { get; set; }

		public string UserId { get; set; }

		public string Email { get; set; }

		public string OfficeId { get; set; }

		public string Role { get; set; }

		public string OfficeName { get; set; }

		public string OfficeAddress1 { get; set; }

		public string OfficeAddress2 { get; set; }

		public string OfficeCity { get; set; }

		public string OfficeState { get; set; }

		public string OfficeZip { get; set; }

		public string OfficePhone { get; set; }

		public bool UserExists { get; set; }
	}
}
