using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Configuration;

namespace Gabriels.CRM.BusinessLayer.Contacts
{
	[Authorize(new[] { PermissionKey.EditContactsStatus })]
	public class ContactStatusBulkHandlerBL: BaseBL, IContactStatusBulkHandlerBL
	{
		private readonly IContactsDAL _contactsDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		// private readonly IMetadataMapperFactory _metadataMapperFactory;
		private readonly IConfigurationBL _configurationBL;

		// public ContactStatusBulkHandlerBL(IApplicationUserProvider applicationUserProvider, IContactsDAL contactsDAL, IMetadataMapperFactory metadataMapperFactory)
		public ContactStatusBulkHandlerBL(IApplicationUserProvider applicationUserProvider, IContactsDAL contactsDAL, IConfigurationBL configurationBL)
		{
			_applicationUserProvider = applicationUserProvider;
			_contactsDAL = contactsDAL;
			_configurationBL = configurationBL;
		}

		public async Task BulkUpdateContactStatusAsync(IEnumerable<IntValue> idContacts, int idContactStatus)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			// Robert - the ContactStatusMetadataMapper is used here as static class, seems that it has configurationBL dependancy
			// I was not sure how to go around it - to make the Configuration public property?

			// var contactStatusKeys = await _metadataMapperFactory.ContactStatusMetadataMapper.GetMetadataKeysByIdsAsync(new List<int> { idContactStatus }) ?? Enumerable.Empty<string>();

			var contactStatuses = await _configurationBL.GetContactStatusesAsync(user.IdAppUser);
			var contactStatusKeys = contactStatuses.ToList().Where(c => c.IdContactStatus == idContactStatus);

			if (!(contactStatusKeys.Any() && idContacts.Any()))
				return;

			await _contactsDAL.BulkUpdateContactESStatusAsync(idContacts.ToList().ConvertAll(p => p.Value), contactStatusKeys.First().Key);

			var idContactsInfo = Mapper.Map<IEnumerable<IntValueInfo>>(idContacts);

			await _contactsDAL.BulkUpdateContactStatusAsync(idContactsInfo, idContactStatus, user.IdAppUser);

		}
	}
}
