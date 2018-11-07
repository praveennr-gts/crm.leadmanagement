using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;

namespace Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata
{
	public class PropertyDescriptionTypeMetadataMapper : BaseMetadataMapperBase<PropertyDescriptionType>, IPropertyDescriptionTypeMetadataMapper
	{
		private readonly IConfigurationBL _configurationBL;

		public PropertyDescriptionTypeMetadataMapper(IConfigurationBL configurationBL)
		{
			_configurationBL = configurationBL;
		}

		protected override async Task<IDictionary<int, PropertyDescriptionType>> GetIdDictionary()
		{
			return IdDictionary ?? (IdDictionary = (await _configurationBL.GetPropertyDescriptionTypesAsync()).ToDictionary(item => item.IdPropertyDescriptionType, item => item));
		}

		protected override async Task<IDictionary<string, PropertyDescriptionType>> GetKeyDictionary()
		{
			return KeyDictionary ?? (KeyDictionary = (await _configurationBL.GetPropertyDescriptionTypesAsync()).ToDictionary(item => item.Key, item => item));
		}
	}
}