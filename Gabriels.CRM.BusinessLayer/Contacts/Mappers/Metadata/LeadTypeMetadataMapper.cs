using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.ContextDataProvider;

namespace Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata
{
	public class LeadTypeMetadataMapper : BaseMetadataMapperBase<LeadType>, ILeadTypeMetadataMapper
	{
		private readonly IConfigurationBL _configurationBL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IDynamicDataProviderFactory _dynamicDataProviderFactory;

		private const string leadTypeMetadataKeyDictionaryCacheKeyFormat = "leadTypeMetadataKeyDictionary_idaccg_idacc_{0}_{1}";

		public LeadTypeMetadataMapper(IConfigurationBL configurationBL, IApplicationUserProvider applicationUserProvider, IDynamicDataProviderFactory dynamicDataProviderFactory)
		{
			_configurationBL = configurationBL;
			_applicationUserProvider = applicationUserProvider;
			_dynamicDataProviderFactory = dynamicDataProviderFactory;
		}

		protected override async Task<IDictionary<int, LeadType>> GetIdDictionary()
		{
			return IdDictionary ?? (IdDictionary = (await _configurationBL.GetLeadTypesAsync()).ToDictionary(item => item.IdLeadType, item => item));
		}

		protected override async Task<IDictionary<string, LeadType>> GetKeyDictionary()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var cacheKey = string.Format(leadTypeMetadataKeyDictionaryCacheKeyFormat, user.CurrentContext.IdAccountGroup, user.CurrentContext.IdAccount);

			var dictionary = (IDictionary<string, LeadType>)_dynamicDataProviderFactory.CacheDataProvider[cacheKey];

			if (dictionary != null) return dictionary;

			var leadTypes = await _configurationBL.GetLeadTypesAsync(user.CurrentContext.IdAccountGroup, user.CurrentContext.IdAccount);

			dictionary = new ConcurrentDictionary<string, LeadType>();

			foreach(var leadType in leadTypes){
				if(!dictionary.ContainsKey(leadType.Key)){
					dictionary.Add(leadType.Key, leadType);
				}
			}

			_dynamicDataProviderFactory.CacheDataProvider[cacheKey] = dictionary;

			return dictionary;
		}
	}
}