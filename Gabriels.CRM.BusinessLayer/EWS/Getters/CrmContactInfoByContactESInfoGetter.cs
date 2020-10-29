using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Castle.Core.Internal;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.DXServiceProxy;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayer.Entities.EWS;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;

namespace Gabriels.CRM.BusinessLayer.EWS.Getters
{
	public class CrmContactInfoByContactESInfoGetter : BaseBL, ICrmContactInfoByContactESInfoGetter
	{
		private readonly IContactsDAL _contactsDAL;
		private readonly IDXServiceProxyBL _dxServiceProxyBL;
		private readonly IMetadataMapperFactory _metadataMapperFactory;

		public CrmContactInfoByContactESInfoGetter(IContactsDAL contactsDAL, IDXServiceProxyBL dxServiceProxyBL, IMetadataMapperFactory metadataMapperFactory)
		{
			_contactsDAL = contactsDAL;
			_dxServiceProxyBL = dxServiceProxyBL;
			_metadataMapperFactory = metadataMapperFactory;
		}

		public CrmContactInfo GetRecordAsync(ContactESInfo contactESInfo, int syncType)
		{
			if (contactESInfo == null)
			{
				return null;
			}
			// check the type
			SyncProviderType exchangeSyncType = (SyncProviderType)syncType;

			var crmContactInfo = Mapper.Map<CrmContactInfo>(contactESInfo);

			if (contactESInfo.Phones.Any())
			{
				crmContactInfo.Phone = contactESInfo.Phones.Where(phone => phone.IsPrimary).Select(phone => phone.Phone).FirstOrDefault();				
			}

			if (contactESInfo.Emails.Any())
			{
				crmContactInfo.Email = contactESInfo.Phones.Where(phone => phone.IsPrimary).Select(phone => phone.Phone).FirstOrDefault();
			}

			if (exchangeSyncType == SyncProviderType.ExchangeOffice365)
            {
				crmContactInfo.ExternalSyncId = contactESInfo.ExternalSyncInfo.ExchangeOffice365;
            }
			else if(exchangeSyncType == SyncProviderType.ExchangeServer)
            {
				crmContactInfo.ExternalSyncId = contactESInfo.ExternalSyncInfo.ExchangeServer;
			}

			return crmContactInfo;
		}
	}
}