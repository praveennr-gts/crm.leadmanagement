using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;

namespace Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata
{
	public class PropertyPurposeMetadataMapper : BaseMetadataMapperBase<PropertyPurpose>, IPropertyPurposeMetadataMapper
	{
		private readonly IConfigurationBL _configurationBL;

		public PropertyPurposeMetadataMapper(IConfigurationBL configurationBL)
		{
			_configurationBL = configurationBL;
		}

		protected override async Task<IDictionary<int, PropertyPurpose>> GetIdDictionary()
		{
			return IdDictionary ?? (IdDictionary = (await _configurationBL.GetPropertyPurposesAsync()).ToDictionary(item => item.IdPropertyPurpose, item => item));
		}

		protected override async Task<IDictionary<string, PropertyPurpose>> GetKeyDictionary()
		{
			return KeyDictionary ?? (KeyDictionary = (await _configurationBL.GetPropertyPurposesAsync()).ToDictionary(item => item.Key, item => item));
		}
	}
}