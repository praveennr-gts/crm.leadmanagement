using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using Gabriels.CRM.ApplicationService.Models.Contacts;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Logging;

#pragma warning disable 4014
#pragma warning disable 1998

namespace Gabriels.CRM.ApplicationService.Controllers
{
	public class ElasticSearchContactSyncController : ApiController
	{
		private readonly IContactsBL _contactsBL;

		//TODO - Refactor ConfigurationManager.AppSettings usage: This needs to be moved in a Configuration Provider => see CRMListingsSqlConfigurationProvider as an example
		private readonly int _recordsPerPage = int.Parse(ConfigurationManager.AppSettings["LogsPerPage"]);

		private const string InsertAction = "insert";
		private const string UpdateAction = "update";
		private const string DeleteAction = "delete";


		public ElasticSearchContactSyncController(IContactsBL contactsBL)
		{
			_contactsBL = contactsBL;
		}

		[Route("api/ElasticSearchContactSync/PerformSynchronization")]
		public async Task<HttpResponseMessage> PerformSynchronization([FromBody] ContactChangeLog contactChangeLog)
		{
			if (string.Equals(contactChangeLog.Action, InsertAction, StringComparison.CurrentCultureIgnoreCase))
			{
				await _contactsBL.IndexByIdContactAsync(contactChangeLog.IdContact).ContinueWith(async task => await _contactsBL.UpdateContactChangeLogStatusAsync(contactChangeLog.IdContactChangeLog, true));
			}
			else if (string.Equals(contactChangeLog.Action, UpdateAction, StringComparison.CurrentCultureIgnoreCase))
			{
				await _contactsBL.UpdatePartialByIdContactAsync(contactChangeLog.IdContact).ContinueWith(async task => await _contactsBL.UpdateContactChangeLogStatusAsync(contactChangeLog.IdContactChangeLog, true));
			}
			else if (string.Equals(contactChangeLog.Action, DeleteAction, StringComparison.CurrentCultureIgnoreCase))
			{
				await _contactsBL.DeleteContactAsync(contactChangeLog.IdContact, true).ContinueWith(async task => await _contactsBL.UpdateContactChangeLogStatusAsync(contactChangeLog.IdContactChangeLog, true));
			}
			else
			{
				return new HttpResponseMessage(HttpStatusCode.BadRequest);
			}

			return new HttpResponseMessage(HttpStatusCode.OK);
		}

		[Route("api/ElasticSearchContactSync/PerformSynchronizationFireAndForget")]
		public async Task<HttpResponseMessage> PerformSynchronizationFireAndForget([FromBody] ContactChangeLog contactChangeLog)
		{
			Task.Run(async () => await PerformSynchronization(contactChangeLog));

			return new HttpResponseMessage(HttpStatusCode.OK);
		}

		[Route("api/ElasticSearchContactSync/ProcessPendingContacts")]
		public async Task<HttpResponseMessage> ProcessPendingContacts()
		{
			var logs = await _contactsBL.GetUnprocessedContactChangeLogsAsync();

			IEnumerable<ContactChangeLog> logsToBeProcessed = null;
			var recordCount = 0;
			var pageNumber = 1;

			do
			{
				logsToBeProcessed = logs.Skip(recordCount).Take(_recordsPerPage).ToList();

				await Task.WhenAll(logsToBeProcessed.Select(log => PerformSynchronization(log)).ToArray());

				recordCount = pageNumber * _recordsPerPage;

				pageNumber++;

			} while (logsToBeProcessed.Any());

			return new HttpResponseMessage(HttpStatusCode.OK);
		}
	}
}