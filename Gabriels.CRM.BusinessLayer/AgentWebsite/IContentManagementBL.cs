using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public interface IContentManagementBL
	{
		Task<IEnumerable<Section>> GetContentSectionsAsync(int idAppUser);

		Task<bool> SetContentSectionsAsync(int idAppUser, List<Section> sections);

		Task<bool> SetContentSectionStatusAsync(int idAppUser, int id, bool active);


		Task<IEnumerable<Tile>> GetContentCustomTilesAsync(int idAppUser);

		Task<bool> SetContentCustomTilesAsync(int idAppUser, List<Tile> tiles);

		Task<bool> ReorderTilesAsync(int idAppUser, int id, int newOrderNo);


		Task<IEnumerable<Widget>> GetContentPropertyWidgetsAsync(int idAppUser);

		Task<bool> SetContentPropertyWidgets(int idAppUser, List<Widget> widgets);


		Task<IEnumerable<CustomContent>> GetCustomContentAsync(int idAppUser, int? contentId);

		Task<bool> SaveCustomContentAsync(int idAppUser, List<CustomContent> customContents);
		
		Task<bool> SaveCustomContentStatusAsync(int idAppUser, CustomContent customContent);
	}
}
