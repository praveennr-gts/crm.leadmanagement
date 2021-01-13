using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;

namespace Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata
{
	public class LevelOfInterestMetadataMapper : BaseMetadataMapperBase<LevelOfInterest>, ILevelOfInterestMetadataMapper
	{
		private readonly IConfigurationBL _configurationBL;

		public LevelOfInterestMetadataMapper(IConfigurationBL configurationBL)
		{
			_configurationBL = configurationBL;
		}

		protected override async Task<IDictionary<int, LevelOfInterest>> GetIdDictionary()
		{
			return IdDictionary ?? (IdDictionary = (await _configurationBL.GetLevelOfInterestAsync()).ToDictionary(item => item.IdLevelOfInterest, item => item));
		}

		protected override async Task<IDictionary<string, LevelOfInterest>> GetKeyDictionary()
		{
			return KeyDictionary ?? (KeyDictionary = (await _configurationBL.GetLevelOfInterestAsync()).ToDictionary(item => item.Key, item => item));
		}
	}
}