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
	[Authorize(new[] { PermissionKey.BulkEditContactsStatus })]
	public class ContactStatusBulkHandlerBL: BaseBL, IContactStatusBulkHandlerBL
	{
		private readonly IContactsDAL _contactsDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IMetadataMapperFactory _metadataMapperFactory;
		

		public ContactStatusBulkHandlerBL(IApplicationUserProvider applicationUserProvider, IContactsDAL contactsDAL, IMetadataMapperFactory metadataMapperFactory)
		{ 
			_applicationUserProvider = applicationUserProvider;
			_contactsDAL = contactsDAL;
			_metadataMapperFactory = metadataMapperFactory;
		}

		public async Task BulkUpdateContactStatusAsync(IEnumerable<IntValue> idContacts, int idContactStatus)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			// Robert - the ContactStatusMetadataMapper is used here as static class, seems that it has configurationBL dependancy
			// I was not sure how to go around it - to make the Configuration public property?

			var contactStatusKeys = await _metadataMapperFactory.ContactStatusMetadataMapper.GetMetadataKeysByIdsAsync(new List<int> { idContactStatus }) ?? Enumerable.Empty<string>();

			if (!(contactStatusKeys.Any() && idContacts.Any()))
				return;

			var idContactsInfo = Mapper.Map<IEnumerable<IntValueInfo>>(idContacts);

			var dateLastActive = await _contactsDAL.BulkUpdateContactStatusAsync(idContactsInfo, idContactStatus, user.IdAppUser);

			await _contactsDAL.BulkUpdateContactESStatusAsync(idContacts.ToList().ConvertAll(p => p.Value), contactStatusKeys.First(), dateLastActive);

			

		}
	}
}
