using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Account
{
	public class User : IBusinessEntity
	{
		public int IdAppUser { get; set; }
		public int IdWebsite { get; set; }
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public string Email { get; set; }
		public string ReplyToEmail { get; set; }
		public string ContextName { get; set; }
		public string IdRecord { get; set; }
		public int RecordType { get; set; }
		public int IdUserStatus { get; set; }
		public string Company { get; set; }
		public string Office { get; set; }
	}
}
