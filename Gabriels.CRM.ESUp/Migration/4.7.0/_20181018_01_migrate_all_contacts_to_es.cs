using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Gabriels.CRM.ESUp.MigrationCore;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.ESUp.Migration._4._7._0
{
	public class _20181018_01_migrate_all_contacts_to_es : IMigrationCode
	{
		readonly ConcurrentBag<int> idBag = new ConcurrentBag<int>();

		readonly IContactsESBL contactsESBL = Container.Resolve<IContactsESBL>();


		public async Task Rollout()
		{

			IEnumerable<int> contactsIds = await contactsESBL.GetAllContactsIdsAsync();

			RolloutInternal(contactsIds);

			if (!idBag.IsEmpty)
			{
				RolloutInternal(idBag.ToArray());
			}
		}

		private async Task RolloutInternal(IEnumerable<int> idContacts)
		{

			Parallel.ForEach(idContacts, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, async idContact =>
			{
				try
				{
					//map to ES entity
					contactsESBL.GetContactESInfoFromDbByIdContact(idContact);

					//call ES dal
				}
				catch (Exception ex)
				{
					idBag.Add(idContact);
				}
			});
		}

		public Task Rollback()
		{
			throw new NotImplementedException();
		}
	}
}
