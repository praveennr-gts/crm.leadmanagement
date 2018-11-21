using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;

namespace Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata
{
	public class PropertyTypeMetadataMapper : BaseMetadataMapperBase<PropertyType>, IPropertyTypeMetadataMapper
	{
		private readonly IConfigurationBL _configurationBL;

		public PropertyTypeMetadataMapper(IConfigurationBL configurationBL)
		{
			_configurationBL = configurationBL;
		}

		protected override async Task<IDictionary<int, PropertyType>> GetIdDictionary()
		{
			return IdDictionary ?? (IdDictionary = (await _configurationBL.GetPropertyTypesAsync()).ToDictionary(item => item.IdPropertyType, item => item));
		}

		protected override async Task<IDictionary<string, PropertyType>> GetKeyDictionary()
		{
			return KeyDictionary ?? (KeyDictionary = (await _configurationBL.GetPropertyTypesAsync()).ToDictionary(item => item.Key, item => item));
		}
	}
}