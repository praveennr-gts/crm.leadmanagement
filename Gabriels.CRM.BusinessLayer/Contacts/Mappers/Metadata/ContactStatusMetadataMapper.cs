using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;

namespace Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata
{
	public class ContactStatusMetadataMapper : BaseMetadataMapperBase<ContactStatus>, IContactStatusMetadataMapper
	{
		private readonly IConfigurationBL _configurationBL;

		public ContactStatusMetadataMapper(IConfigurationBL configurationBL)
		{
			_configurationBL = configurationBL;
		}

		protected override async Task<IDictionary<int, ContactStatus>> GetIdDictionary()
		{
			return IdDictionary ?? (IdDictionary = (await _configurationBL.GetContactStatusesAsync()).ToDictionary(item => item.IdContactStatus, item => item));
		}

		protected override async Task<IDictionary<string, ContactStatus>> GetKeyDictionary()
		{
			return KeyDictionary ?? (KeyDictionary = (await _configurationBL.GetContactStatusesAsync()).ToDictionary(item => item.Key, item => item));
		}
	}
}