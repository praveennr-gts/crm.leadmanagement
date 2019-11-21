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
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;

namespace Gabriels.CRM.BusinessLayer.Contacts
{
	[Authorize(new[] { PermissionKey.EditContactsTypes })]
	public class ContactTypesBulkHandlerBL  : BaseBL, IContactTypesBulkHandlerBL
	{
		private readonly IContactsDAL _contactsDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IMetadataMapperFactory _metadataMapperFactory;

		public ContactTypesBulkHandlerBL(IApplicationUserProvider applicationUserProvider, IContactsDAL contactsDAL, IMetadataMapperFactory metadataMapperFactory)
		{
			_applicationUserProvider = applicationUserProvider;
			_contactsDAL = contactsDAL;
			_metadataMapperFactory = metadataMapperFactory;


		}

		public async Task BulkUpdateContactTypesAsync(IEnumerable<IntValue> idContacts, IEnumerable<ContactType> contactTypes)
		{
			var user = _applicationUserProvider.GetApplicationUser();
		
			var contactTypeKeys = contactTypes != null
					? await _metadataMapperFactory.ContactTypeMetadataMapper.GetMetadataKeysByIdsAsync(contactTypes.ToList().ConvertAll(item => item.IdContactType))
					: Enumerable.Empty<string>();

			if (!(contactTypeKeys.Any() && idContacts.Any()))
				return;
		
			await _contactsDAL.BulkUpdateContactESTypesAsync(idContacts.ToList().ConvertAll(p => p.Value), contactTypeKeys);
		
			var idContactsInfo = Mapper.Map<IEnumerable<IntValueInfo>>(idContacts);
			var idContactTypesInfo = Mapper.Map<IEnumerable<ContactTypeInfo>>(contactTypes);

			await _contactsDAL.BulkUpdateContactTypesAsync(idContactsInfo, idContactTypesInfo, user.IdAppUser);

		}
	}
}

