using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using Gabriels.CRM.ApplicationService.Models;
using Gabriels.CRM.ApplicationService.Models.Contacts;
using Gabriels.CRM.BusinessLayer.Contacts;
#pragma warning disable 4014
#pragma warning disable 1998

namespace Gabriels.CRM.ApplicationService.Controllers
{
	public class ElasticSearchContactSyncController : ApiController
	{
		private readonly IContactsBL _contactsBL;

		private const string InsertAction = "insert";
		private const string UpdateAction = "update";
		private const string DeleteAction = "delete";

		public ElasticSearchContactSyncController(IContactsBL contactsBL)
		{
			_contactsBL = contactsBL;
		}

		public async Task<HttpResponseMessage> PerformSynchronization([FromBody] ContactSyncModel model)
		{
			if (string.Equals(model.Action, InsertAction, StringComparison.CurrentCultureIgnoreCase))
			{
				Task.Run(async () => await _contactsBL.IndexByIdContactAsync(model.IdContact).ContinueWith(async task => await _contactsBL.UpdateContactChangeLogStatusAsync(model.IdContactChangeLog, true)));
			}
			else if (string.Equals(model.Action, UpdateAction, StringComparison.CurrentCultureIgnoreCase))
			{
				Task.Run(async ()=> await _contactsBL.UpdatePartialByIdContactAsync(model.IdContact).ContinueWith(async task => await _contactsBL.UpdateContactChangeLogStatusAsync(model.IdContactChangeLog, true)));
			}
			else if (string.Equals(model.Action, DeleteAction, StringComparison.CurrentCultureIgnoreCase))
			{
				Task.Run(async () => await _contactsBL.DeleteContactAsync(model.IdContact, true).ContinueWith(async task => await _contactsBL.UpdateContactChangeLogStatusAsync(model.IdContactChangeLog, true)));
			}
			else
			{
				return new HttpResponseMessage(HttpStatusCode.BadRequest);
			}

			return new HttpResponseMessage(HttpStatusCode.OK);
		}
	}
}