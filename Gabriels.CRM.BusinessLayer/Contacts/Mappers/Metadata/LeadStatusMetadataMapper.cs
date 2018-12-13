using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;

namespace Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata
{
	public class LeadStatusMetadataMapper : BaseMetadataMapperBase<LeadStatus>, ILeadStatusMetadataMapper
	{
		private readonly IConfigurationBL _configurationBL;

		public LeadStatusMetadataMapper(IConfigurationBL configurationBL)
		{
			_configurationBL = configurationBL;
		}

		protected override async Task<IDictionary<int, LeadStatus>> GetIdDictionary()
		{
			return IdDictionary ?? (IdDictionary = (await _configurationBL.GetLeadStatusesAsync()).ToDictionary(item => item.IdLeadStatus, item => item));
		}

		protected override async Task<IDictionary<string, LeadStatus>> GetKeyDictionary()
		{
			return KeyDictionary ?? (KeyDictionary = (await _configurationBL.GetLeadStatusesAsync()).ToDictionary(item => item.Key, item => item));
		}
	}
}