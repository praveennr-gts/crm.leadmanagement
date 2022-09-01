using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public class ContentManagementBL : BaseBL, IContentManagementBL
	{
		private readonly IContentManagementDAL _contentManagementDAL;

		public ContentManagementBL(IContentManagementDAL contentManagementDAL)
		{
			_contentManagementDAL = contentManagementDAL;
		}

		public async Task<IEnumerable<Section>> GetContentSectionsAsync(int idAppUser)
		{
			var result = await _contentManagementDAL.GetContentSectionsAsync(idAppUser);
			return Mapper.Map<IEnumerable<Section>>(result);
		}

		public async Task<bool> SetContentSectionStatusAsync(int idAppUser, int idSection, bool active)
		{
			return await _contentManagementDAL.SetContentSectionStatusAsync(idAppUser, idSection, active) > 0;
		}

		public async Task<IEnumerable<Tile>> GetContentCustomTilesAsync(int idAppUser)
		{
			var result = await _contentManagementDAL.GetContentCustomTilesAsync(idAppUser);
			return Mapper.Map<IEnumerable<Tile>>(result);
		}

		public async Task<bool> SetContentCustomTilesAsync(int idAppUser, List<Tile> tiles)
		{
			var tilesInfo = Mapper.Map<List<TileInfo>>(tiles);
			return await _contentManagementDAL.SetContentCustomTilesAsync(idAppUser, tilesInfo) > 0;
		}

		public async Task<IEnumerable<Widget>> GetContentPropertyWidgetsAsync(int idAppUser)
		{
			var result = await _contentManagementDAL.GetContentPropertyWidgetsAsync(idAppUser);
			return Mapper.Map<IEnumerable<Widget>>(result);
		}

		public async Task<bool> SetContentPropertyWidgets(int idAppUser, List<Widget> widgets)
		{
			var widgetsInfo = Mapper.Map<List<WidgetInfo>>(widgets);
			return await _contentManagementDAL.SetContentPropertyWidgets(idAppUser, widgetsInfo) > 0;
		}
	}
}
