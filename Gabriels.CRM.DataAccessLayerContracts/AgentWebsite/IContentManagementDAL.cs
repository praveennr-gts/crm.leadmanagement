using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.AgentWebsite
{
	public interface IContentManagementDAL
	{
		Task<IEnumerable<SectionInfo>> GetContentSectionsAsync(int idAppUser);

		Task<int> SetContentSectionStatusAsync(int idAppUser, int idSection, bool active);
		

		Task<IEnumerable<TileInfo>> GetContentCustomTilesAsync(int idAppUser);

		Task<int> SetContentCustomTilesAsync(int idAppUser, List<TileInfo> tilesInfo);


		Task<IEnumerable<WidgetInfo>> GetContentPropertyWidgetsAsync(int idAppUser);

		Task<int> SetContentPropertyWidgets(int idAppUser, List<WidgetInfo> widgetsInfo);


		Task<object> GetCustomContentAsync(int idAppUser, int? contentId);

		Task<int> SaveCustomContentAsync(int idAppUser, CustomContentInfo customContentInfo);
	}
}
