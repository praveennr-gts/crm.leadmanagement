using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;

namespace Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata
{
	public class LifestyleMetadataMapper : BaseMetadataMapperBase<LifeStyle>, ILifestyleMetadataMapper
	{
		private readonly IConfigurationBL _configurationBL;

		public LifestyleMetadataMapper(IConfigurationBL configurationBL)
		{
			_configurationBL = configurationBL;
		}

		protected override async Task<IDictionary<int, LifeStyle>> GetIdDictionary()
		{
			return IdDictionary ?? (IdDictionary = (await _configurationBL.GetLifeStylesAsync()).ToDictionary(item => item.IdLifeStyle, item => item));
		}

		protected override async Task<IDictionary<string, LifeStyle>> GetKeyDictionary()
		{
			return KeyDictionary ?? (KeyDictionary = (await _configurationBL.GetLifeStylesAsync()).ToDictionary(item => item.Key, item => item));
		}
	}
}