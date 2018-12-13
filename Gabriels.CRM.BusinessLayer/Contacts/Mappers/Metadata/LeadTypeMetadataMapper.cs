using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;

namespace Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata
{
	public class LeadTypeMetadataMapper : BaseMetadataMapperBase<LeadType>, ILeadTypeMetadataMapper
	{
		private readonly IConfigurationBL _configurationBL;

		public LeadTypeMetadataMapper(IConfigurationBL configurationBL)
		{
			_configurationBL = configurationBL;
		}

		protected override async Task<IDictionary<int, LeadType>> GetIdDictionary()
		{
			return IdDictionary ?? (IdDictionary = (await _configurationBL.GetLeadTypesAsync()).ToDictionary(item => item.IdLeadType, item => item));
		}

		protected override async Task<IDictionary<string, LeadType>> GetKeyDictionary()
		{
			return KeyDictionary ?? (KeyDictionary = (await _configurationBL.GetLeadTypesAsync()).ToDictionary(item => item.Key, item => item));
		}
	}
}