using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public interface IContentManagementBL
	{
		Task<IEnumerable<Section>> GetContentSectionsAsync(int idAppUser, bool isAgent = true);

		Task<bool> SetContentSectionsAsync(int idAppUser, List<Section> sections, bool isAgent = true);

		Task<bool> SetContentSectionStatusAsync(int idAppUser, int id, bool active, bool isAgent = true);


		Task<IEnumerable<Tile>> GetContentCustomTilesAsync(int idAppUser, bool isAgent = true);

		Task<bool> SetContentCustomTilesAsync(int idAppUser, List<Tile> tiles, bool isAgent = true);

		Task<bool> ReorderTilesAsync(int idAppUser, int id, int newOrderNo, bool isAgent = true);


		Task<IEnumerable<Widget>> GetContentPropertyWidgetsAsync(int idAppUser, bool isAgent = true);

		Task<bool> SetContentPropertyWidgets(int idAppUser, List<Widget> widgets, bool isAgent = true);


		Task<IEnumerable<CustomContent>> GetCustomContentAsync(int idAppUser, int? contentId, bool isAgent = true);

		Task<bool> SaveCustomContentAsync(int idAppUser, List<CustomContent> customContents, bool isAgent = true);

		Task<bool> SaveCustomContentStatusAsync(int idAppUser, CustomContent customContent, bool isAgent = true);

		Task<Tuple<int, string, string, string>> GetAboutUsAsync(int idAppUser);

		Task<bool> SetAboutUsAsync(int idAppUser, string title, string text, string backgroundImageUrl);
	}
}
