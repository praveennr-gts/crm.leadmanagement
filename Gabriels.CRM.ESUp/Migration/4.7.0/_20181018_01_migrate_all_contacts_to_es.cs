using System;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.ESUp.MigrationCore;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.ESUp.Migration._4._7._0
{
	public class _20181018_01_migrate_all_contacts_to_es : IMigrationCode
	{
		public void Rollout()
		{
			var bl = Container.Resolve<IContactsBL>();
		}

		public void Rollback()
		{
			throw new NotImplementedException();
		}
	}
}
