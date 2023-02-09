using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using System.Collections.Generic;
using System.Linq;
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

		public async Task<bool> SetContentSectionsAsync(int idAppUser, List<Section> sections)
		{
			var sectionInfos = Mapper.Map<List<SectionInfo>>(sections);
			return await _contentManagementDAL.SetContentSectionsAsync(idAppUser, sectionInfos) > 0;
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

		public async Task<bool> ReorderTilesAsync(int idAppUser, int id, int newOrderNo)
		{
			var allTiles = (await GetContentCustomTilesAsync(idAppUser)).ToList();

			// check for index out of bounds and for no tiles
			if (id <= 0 || newOrderNo <= 0 || !allTiles.Any())
			{
				return false;
			}

			// get tile for requested id
			var reorderedTiles = allTiles.FirstOrDefault(tile => tile.Id == id);
			if (reorderedTiles == null)
			{
				return false;
			}

			// if tile already on order no position, return true
			if (reorderedTiles.OrderNo == newOrderNo)
			{
				return true;
			}

			// order tiles in an array
			var orderedTiles = allTiles.OrderBy(s => s.OrderNo).ToArray();
			if (newOrderNo > orderedTiles.Length)
			{
				return false;
			}

			// make sure you have consecutive values for order numbers
			for (var tileIndex = 0; tileIndex < orderedTiles.Length; tileIndex++)
			{
				orderedTiles[tileIndex].OrderNo = tileIndex + 1;
			}

			// if tile already on order no position, return true
			if (reorderedTiles.OrderNo == newOrderNo)
			{
				return true;
			}

			// make room for new order
			if (newOrderNo < reorderedTiles.OrderNo)
			{
				for (var i = newOrderNo - 1; i < reorderedTiles.OrderNo - 1; i++)
				{
					orderedTiles[i].OrderNo++;
				}
			}
			else
			{
				for (var i = reorderedTiles.OrderNo; i < newOrderNo; i++)
				{
					orderedTiles[i].OrderNo--;
				}
			}

			// place element on newOrderNo position and save list
			reorderedTiles.OrderNo = newOrderNo;
			return await SetContentCustomTilesAsync(idAppUser, orderedTiles.ToList());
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


		public async Task<IEnumerable<CustomContent>> GetCustomContentAsync(int idAppUser, int? contentId)
		{
			var result = await _contentManagementDAL.GetCustomContentAsync(idAppUser, contentId);
			return Mapper.Map<IEnumerable<CustomContent>>(result);
		}

		public async Task<bool> SaveCustomContentAsync(int idAppUser, List<CustomContent> customContents)
		{
			var customContentInfos = Mapper.Map<List<CustomContentInfo>>(customContents);
			return await _contentManagementDAL.SaveCustomContentAsync(idAppUser, customContentInfos) > 0;
		}

		public async Task<bool> SaveCustomContentStatusAsync(int idAppUser, CustomContent customContent)
		{
			var customContentInfo = Mapper.Map<CustomContentInfo>(customContent);
			return await _contentManagementDAL.SaveCustomContentStatusAsync(idAppUser, customContentInfo) > 0;
		}
	}
}
