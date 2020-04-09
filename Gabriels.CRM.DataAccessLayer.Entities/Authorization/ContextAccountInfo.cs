using Slapper;

namespace Gabriels.CRM.DataAccessLayer.Entities.Authorization
{
	public class ContextAccountInfo
	{
		[AutoMapper.Id]
		public int IdAppUserContext { get; set; }

		public int IdAccountGroup { get; set; }
		
		public int IdAccount { get; set; }
		
		public string AccountHierarchy { get; set; }
	}
}
