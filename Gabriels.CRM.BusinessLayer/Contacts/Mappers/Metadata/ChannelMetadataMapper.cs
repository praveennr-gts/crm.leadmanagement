using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;

namespace Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata
{
	public class ChannelMetadataMapper : BaseMetadataMapperBase<Channel>, IChannelMetadataMapper
	{
		private readonly IConfigurationBL _configurationBL;

		public ChannelMetadataMapper(IConfigurationBL configurationBL)
		{
			_configurationBL = configurationBL;

			_configurationBL.GetChannelsAsync();
		}

		protected override async Task<IDictionary<int, Channel>> GetIdDictionary()
		{
			return IdDictionary ?? (IdDictionary = (await _configurationBL.GetChannelsAsync()).ToDictionary(item => item.IdChannel, item => item));
		}

		protected override async Task<IDictionary<string, Channel>> GetKeyDictionary()
		{
			return KeyDictionary ?? (KeyDictionary = (await _configurationBL.GetChannelsAsync()).ToDictionary(item => item.Key, item => item));
		}
	}
}