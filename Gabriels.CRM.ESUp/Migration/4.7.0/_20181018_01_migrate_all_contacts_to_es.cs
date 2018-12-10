using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.ESUp.MigrationCore;
using Gabriels.CRM.ModuleContainer;
using log4net;

namespace Gabriels.CRM.ESUp.Migration._4._7._0
{
	public class _20181018_01_migrate_all_contacts_to_es : IMigrationCode
	{
		private readonly ConcurrentBag<int> idBag = new ConcurrentBag<int>();

		private readonly IContactsBL contactsBL = Container.Resolve<IContactsBL>();

		private Lazy<int> MigrationRecordCount = new Lazy<int>(() => int.Parse(ConfigurationManager.AppSettings["MigrationRecordCount"]));
		private Lazy<int> MigrationPartitionNumber = new Lazy<int>(() => int.Parse(ConfigurationManager.AppSettings["MigrationPartitionNumber"]));
		private Lazy<int> MigrationPartitionIndex = new Lazy<int>(() => int.Parse(ConfigurationManager.AppSettings["MigrationPartitionIndex"]));

		private ILog Logger = LogManager.GetLogger("ESUpExceptionLogger");


		public async Task Rollout()
		{
			var pageNumber = 1;
			var recordsPerPage = MigrationRecordCount.Value;
			IEnumerable<int> contactsIds = null;
			var start = DateTime.Now;
			var limit = int.MaxValue;
			var recordCount = 0;

			var allContactsIds = await contactsBL.GetContactsIdsAsync(pageNumber, int.MaxValue);

			var partitionSize = allContactsIds.Count() / MigrationPartitionNumber.Value + 1;

			allContactsIds = allContactsIds.Skip((MigrationPartitionIndex.Value - 1) * partitionSize).Take(partitionSize).ToList();

			do
			{
				contactsIds = allContactsIds.Skip(recordCount).Take(recordsPerPage).ToList();
				//contactsIds = await contactsBL.GetContactsIdsAsync(pageNumber, recordsPerPage);

				await RolloutInternal(contactsIds);

				recordCount = pageNumber * recordsPerPage;

				Console.WriteLine("Elapsed time: " + (DateTime.Now - start).TotalSeconds + " - record count: " + recordCount);

				pageNumber++;

			} while (contactsIds.Any() && recordCount < limit);

			Console.ReadLine();
		}

		private async Task RolloutInternal(IEnumerable<int> idContacts)
		{
			List<Task> taskCollection = new List<Task>();

			foreach (var idContact in idContacts)
			{
				var localIdContact = idContact;

				taskCollection.Add(Task.Run(async () =>
				{
					try
					{
						//Console.WriteLine("Processing contact: " + idContact);
						await contactsBL.IndexByIdContactAsync(localIdContact);
						//indexTask.Wait();

						//Console.WriteLine("Processed contact: " + idContact);
					}
					catch (Exception ex)
					{
						Console.WriteLine(ex.GetBaseException().Message);
						Logger.Error(ex.GetBaseException().Message, ex);
						idBag.Add(localIdContact);
					}
				}));

				//taskCollection.Add(contactsBL.IndexByIdContactAsync(localIdContact));
			}
			await Task.WhenAll(taskCollection);
			//Task.WaitAll(taskCollection.ToArray());
		}

		public Task Rollback()
		{
			throw new NotImplementedException();
		}
	}
}
