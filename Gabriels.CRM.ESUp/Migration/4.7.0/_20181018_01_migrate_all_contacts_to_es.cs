using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Gabriels.CRM.ESUp.MigrationCore;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.ESUp.Migration._4._7._0
{
	public class _20181018_01_migrate_all_contacts_to_es : IMigrationCode
	{
		readonly ConcurrentBag<int> idBag = new ConcurrentBag<int>();

		readonly IContactsDAL contactsDAL = Container.Resolve<IContactsDAL>();

		readonly IContactsBL contactsBL = Container.Resolve<IContactsBL>();

		public async Task Rollout()
		{
			IEnumerable<int> contactsIds = await contactsBL.GetAllContactsIdsAsync();

			RolloutInternal(contactsIds);

			if (!idBag.IsEmpty)
			{
				RolloutInternal(idBag.ToArray());
			}
		}

		private async Task RolloutInternal(IEnumerable<int> idContacts)
		{

			//map to ES entity
			var tt = await contactsBL.GetContactESInfoByIdContactAsync(1);

			//call ES dal
			var ttt = await contactsDAL.Index(tt);

			Parallel.ForEach(idContacts, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, async idContact =>
			{
				try
				{
					//map to ES entity
					var contact = await contactsBL.GetContactESInfoByIdContactAsync(idContact);

					//call ES dal
					var result = await contactsDAL.Index(contact);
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
