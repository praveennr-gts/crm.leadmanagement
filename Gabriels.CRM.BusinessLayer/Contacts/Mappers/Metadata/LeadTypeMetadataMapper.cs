using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Authorization;

namespace Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata
{
	public class LeadTypeMetadataMapper : BaseMetadataMapperBase<LeadType>, ILeadTypeMetadataMapper
	{
		private readonly IConfigurationBL _configurationBL;
		private readonly IApplicationUserProvider _applicationUserProvider;

		public LeadTypeMetadataMapper(IConfigurationBL configurationBL, IApplicationUserProvider applicationUserProvider)
		{
			_configurationBL = configurationBL;
			_applicationUserProvider = applicationUserProvider;
		}

		protected override async Task<IDictionary<int, LeadType>> GetIdDictionary()
		{
			return IdDictionary ?? (IdDictionary = (await _configurationBL.GetLeadTypesAsync()).ToDictionary(item => item.IdLeadType, item => item));
		}

		protected override async Task<IDictionary<string, LeadType>> GetKeyDictionary()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return KeyDictionary ?? (KeyDictionary = (await _configurationBL.GetLeadTypesAsync(user.IdAccountGroup, user.IdAccount)).ToDictionary(item => item.Key, item => item));
		}
	}
}