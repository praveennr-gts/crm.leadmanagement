using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;

namespace Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata
{
	public class ClientCustomerTypeMetadataMapper : BaseMetadataMapperBase<ClientCustomerType>, IClientCustomerTypeMetadataMapper
	{
		private readonly IConfigurationBL _configurationBL;

		public ClientCustomerTypeMetadataMapper(IConfigurationBL configurationBL)
		{
			_configurationBL = configurationBL;
		}

		protected override async Task<IDictionary<int, ClientCustomerType>> GetIdDictionary()
		{
			return IdDictionary ?? (IdDictionary = (await _configurationBL.GetClientCustomerTypesAsync()).ToDictionary(item => item.IdClientCustomerType, item => item));
		}

		protected override async Task<IDictionary<string, ClientCustomerType>> GetKeyDictionary()
		{
			return KeyDictionary ?? (KeyDictionary = (await _configurationBL.GetClientCustomerTypesAsync()).ToDictionary(item => item.Key, item => item));
		}
	}
}