using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Gabriels.CRM.ESUp.MigrationCore;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.ESUp.Migration._4._7._0
{
	public class _20181018_01_migrate_all_contacts_to_es : IMigrationCode
	{
		readonly ConcurrentBag<int> idBag = new ConcurrentBag<int>();

		readonly IContactsDAL contactsDAL = Container.Resolve<IContactsDAL>();


		public async Task Rollout()
		{

			IEnumerable<int> contactsIds = await contactsDAL.GetAllContactsIds();

			RolloutInternal(contactsIds);

			if (!idBag.IsEmpty)
			{
				RolloutInternal(idBag.ToArray());
			}
		}

		private void RolloutInternal(IEnumerable<int> contactsIds)
		{

			Parallel.ForEach(contactsIds, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, contactsId =>
			{
				try
				{
					var contact = contactsDAL.GetContactById(contactsId);

					//map to ES entity

					//call ES dal
				}
				catch (Exception ex)
				{
					idBag.Add(contactsId);
				}
			});
		}

		public Task Rollback()
		{
			throw new NotImplementedException();
		}
	}
}
