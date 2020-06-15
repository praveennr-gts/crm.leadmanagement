using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.DXServiceProxy;
using Gabriels.CRM.DataAccessLayer.Base.Contracts;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Gabriels.CRM.ESUp.MigrationCore;
using Gabriels.CRM.ModuleContainer;
using log4net;

namespace Gabriels.CRM.ESUp.Migration.Base
{
	public abstract class BaseMigrationCode : IMigrationCode
	{
		private readonly ConcurrentBag<int> idBag = new ConcurrentBag<int>();

		protected readonly IContactsDAL contactsDAL = Container.Resolve<IContactsDAL>();
		protected readonly ISqlDataAccessLayer sqlDAL = (ISqlDataAccessLayer)Container.Resolve<IContactsDAL>();
		protected readonly IElasticSearchDataAccessLayer esDAL = (IElasticSearchDataAccessLayer)Container.Resolve<IContactsDAL>();

		protected readonly IDXServiceProxyBL dxService = Container.Resolve<IDXServiceProxyBL>();

		private Lazy<int> MigrationRecordCount = new Lazy<int>(() => int.Parse(ConfigurationManager.AppSettings["MigrationRecordCount"]));
		private Lazy<int> MigrationPartitionNumber = new Lazy<int>(() => int.Parse(ConfigurationManager.AppSettings["MigrationPartitionNumber"]));
		private Lazy<int> MigrationPartitionIndex = new Lazy<int>(() => int.Parse(ConfigurationManager.AppSettings["MigrationPartitionIndex"]));

		private ILog Logger = LogManager.GetLogger("ESUpExceptionLogger");

		public virtual async Task Rollout()
		{
			var pageNumber = 1;
			var recordsPerPage = MigrationRecordCount.Value;
			IEnumerable<dynamic> contactsToBeProcessed = null;
			var start = DateTime.Now;
			var limit = int.MaxValue;
			var recordCount = 0;

			var allContacts = await GetContactsInfoAsync();

			var partitionSize = allContacts.Count() / MigrationPartitionNumber.Value + 1;

			allContacts = allContacts.Skip((MigrationPartitionIndex.Value - 1) * partitionSize).Take(partitionSize).ToList();

			do
			{
				contactsToBeProcessed = allContacts.Skip(recordCount).Take(recordsPerPage).ToList();

				await RolloutInternal(contactsToBeProcessed);

				recordCount = pageNumber * recordsPerPage;

				Console.WriteLine("Elapsed time: " + (DateTime.Now - start).TotalSeconds + " - record count: " + recordCount);

				pageNumber++;

			} while (contactsToBeProcessed.Any() && recordCount < limit);

			Console.ReadLine();
		}

		public abstract Task<IEnumerable<dynamic>> GetContactsInfoAsync();

		private async Task RolloutInternal(IEnumerable<dynamic> contacts)
		{
			List<Task> taskCollection = new List<Task>();

			foreach (var contact in contacts)
			{
				var localContact = contact;

				taskCollection.Add(Task.Run(async () =>
				{
					try
					{
						await ProcessContact(localContact);
					}
					catch (Exception ex)
					{
						Console.WriteLine(ex.GetBaseException().Message);
						Logger.Error(ex.GetBaseException().Message, ex);
						//idBag.Add(int.Parse(localContact.IdContact));
					}
				}));

			}
			await Task.WhenAll(taskCollection);
		}

		public abstract Task ProcessContact(dynamic contact);

		public virtual Task Rollback()
		{
			//throw new NotImplementedException();
			return null;
		}
	}
}
