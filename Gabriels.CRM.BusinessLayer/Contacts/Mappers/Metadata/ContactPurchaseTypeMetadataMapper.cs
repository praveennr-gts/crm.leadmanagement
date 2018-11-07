using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;

namespace Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata
{
	public class ContactPurchaseTypeMetadataMapper : BaseMetadataMapperBase<ContactPurchaseType>, IContactPurchaseTypeMetadataMapper
	{
		private readonly IConfigurationBL _configurationBL;

		public ContactPurchaseTypeMetadataMapper(IConfigurationBL configurationBL)
		{
			_configurationBL = configurationBL;
		}

		protected override async Task<IDictionary<int, ContactPurchaseType>> GetIdDictionary()
		{
			return IdDictionary ?? (IdDictionary = (await _configurationBL.GetPurchaseTypesAsync()).ToDictionary(item => item.IdPurchaseType, item => item));
		}

		protected override async Task<IDictionary<string, ContactPurchaseType>> GetKeyDictionary()
		{
			return KeyDictionary ?? (KeyDictionary = (await _configurationBL.GetPurchaseTypesAsync()).ToDictionary(item => item.Key, item => item));
		}
	}
}