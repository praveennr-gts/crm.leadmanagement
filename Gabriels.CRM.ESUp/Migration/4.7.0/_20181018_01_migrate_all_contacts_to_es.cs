using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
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
			var pageNumber = 1;
			var recordsPerPage = 25;
			IEnumerable<int> contactsIds = null;
			var start = DateTime.Now;
			do
			{
				contactsIds = await contactsBL.GetContactsIdsAsync(pageNumber, recordsPerPage);

				RolloutInternal(contactsIds);

				Console.WriteLine("Processed record count: " + pageNumber * recordsPerPage);

				pageNumber++;

				Console.WriteLine("Elapsed time: "+ (DateTime.Now - start).TotalMinutes);
			} while (contactsIds.Any());
		}

		private async Task RolloutInternal(IEnumerable<int> idContacts)
		{
			List<Task> taskCollection = new List<Task>();

			foreach (var idContact in idContacts)
			{
				Task task = new Task(() =>
				{
					try
					{
						//Console.WriteLine("Processing contact: " + idContact);

						//map to ES entity
						var contact = contactsBL.GetContactESInfoByIdContactAsync(idContact).Result;

						//call ES dal
						var t = contactsDAL.IndexAsync(contact);
						t.Wait();

						//Console.WriteLine("Processed contact: " + idContact);

					}
					catch (Exception ex)
					{
						idBag.Add(idContact);
					}
				});
				task.Start();
				taskCollection.Add(task);
			}

			Task.WaitAll(taskCollection.ToArray());
		}

		public Task Rollback()
		{
			throw new NotImplementedException();
		}
	}
}
