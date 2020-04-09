using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.Authorization
{
	public class ContextAccount
	{
		public int IdAppUserContext { get; set; }

		public virtual int IdAccountGroup { get; set; }

		public virtual int IdAccount { get; set; }

		public virtual string AccountHierarchy { get; set; }
	}
}
