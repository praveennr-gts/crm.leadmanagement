using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.AgentWebsite
{
	public interface IContentManagementDAL
	{
		Task<IEnumerable<SectionInfo>> GetContentSectionsAsync(int idAppUser, bool isAgent = true);

		Task<int> SetContentSectionsAsync(int idAppUser, List<SectionInfo> sectionInfos, bool isAgent = true);

		Task<int> SetContentSectionStatusAsync(int idAppUser, int idSection, bool active, bool isAgent = true);


		Task<IEnumerable<TileInfo>> GetContentCustomTilesAsync(int idAppUser, bool isAgent = true);

		Task<int> SetContentCustomTilesAsync(int idAppUser, List<TileInfo> tilesInfo, bool isAgent = true);


		Task<IEnumerable<WidgetInfo>> GetContentPropertyWidgetsAsync(int idAppUser, bool isAgent = true);

		Task<int> SetContentPropertyWidgets(int idAppUser, List<WidgetInfo> widgetsInfo, bool isAgent = true);


		Task<IEnumerable<CustomContentInfo>> GetCustomContentAsync(int idAppUser, int? contentId, bool isAgent = true);

		Task<int> SaveCustomContentAsync(
			int idAppUser, List<CustomContentInfo> customContentInfos, bool isAgent = true);

		Task<int> SaveCustomContentStatusAsync(int idAppUser, CustomContentInfo customContentInfo, bool isAgent = true);

		Task<AboutUsInfo> GetAboutUsAsync(int idAppUser);

		Task<int> SetAboutUsAsync(int idAppUser, AboutUsInfo aboutUsInfo);
	}
}
