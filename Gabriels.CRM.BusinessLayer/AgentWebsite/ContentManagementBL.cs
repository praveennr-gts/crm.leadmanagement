using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public class ContentManagementBL : BaseBL, IContentManagementBL
	{
		private readonly IContentManagementDAL _contentManagementDAL;

		public ContentManagementBL(IContentManagementDAL contentManagementDAL)
		{
			_contentManagementDAL = contentManagementDAL;
		}

		public async Task<IEnumerable<Section>> GetContentSectionsAsync(int idAppUser, bool isAgent = true)
		{
			var result = await _contentManagementDAL.GetContentSectionsAsync(idAppUser, isAgent);
			return Mapper.Map<IEnumerable<Section>>(result);
		}

		public async Task<bool> SetContentSectionsAsync(int idAppUser, List<Section> sections, bool isAgent = true)
		{
			var sectionInfos = Mapper.Map<List<SectionInfo>>(sections);
			return await _contentManagementDAL.SetContentSectionsAsync(idAppUser, sectionInfos, isAgent) > 0;
		}

		public async Task<bool> SetContentSectionStatusAsync(
			int idAppUser, int idSection, bool active, bool isAgent = true)
			=> await _contentManagementDAL.SetContentSectionStatusAsync(idAppUser, idSection, active, isAgent) > 0;

		public async Task<IEnumerable<Tile>> GetContentCustomTilesAsync(int idAppUser, bool isAgent = true)
		{
			var result = await _contentManagementDAL.GetContentCustomTilesAsync(idAppUser, isAgent);
			return Mapper.Map<IEnumerable<Tile>>(result);
		}

		public async Task<bool> SetContentCustomTilesAsync(int idAppUser, List<Tile> tiles, bool isAgent = true)
		{
			var tilesInfo = Mapper.Map<List<TileInfo>>(tiles);
			return await _contentManagementDAL.SetContentCustomTilesAsync(idAppUser, tilesInfo, isAgent) > 0;
		}

		public async Task<bool> ReorderTilesAsync(int idAppUser, int id, int newOrderNo, bool isAgent = true)
		{
			var allTiles = (await GetContentCustomTilesAsync(idAppUser, isAgent)).ToList();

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
			return await SetContentCustomTilesAsync(idAppUser, orderedTiles.ToList(), isAgent);
		}

		public async Task<IEnumerable<Widget>> GetContentPropertyWidgetsAsync(int idAppUser, bool isAgent = true)
		{
			var result = await _contentManagementDAL.GetContentPropertyWidgetsAsync(idAppUser, isAgent);
			return Mapper.Map<IEnumerable<Widget>>(result);
		}

		public async Task<bool> SetContentPropertyWidgets(int idAppUser, List<Widget> widgets, bool isAgent = true)
		{
			var widgetsInfo = Mapper.Map<List<WidgetInfo>>(widgets);
			return await _contentManagementDAL.SetContentPropertyWidgets(idAppUser, widgetsInfo, isAgent) > 0;
		}


		public async Task<IEnumerable<CustomContent>> GetCustomContentAsync(
			int idAppUser, int? contentId, bool isAgent = true)
		{
			var result = await _contentManagementDAL.GetCustomContentAsync(idAppUser, contentId, isAgent);
			return Mapper.Map<IEnumerable<CustomContent>>(result);
		}

		public async Task<bool> SaveCustomContentAsync(
			int idAppUser, List<CustomContent> customContents, bool isAgent = true)
		{
			var customContentInfos = Mapper.Map<List<CustomContentInfo>>(customContents);
			return await _contentManagementDAL.SaveCustomContentAsync(idAppUser, customContentInfos, isAgent) > 0;
		}

		public async Task<bool> SaveCustomContentStatusAsync(
			int idAppUser, CustomContent customContent, bool isAgent = true)
		{
			var customContentInfo = Mapper.Map<CustomContentInfo>(customContent);
			return await _contentManagementDAL.SaveCustomContentStatusAsync(idAppUser, customContentInfo, isAgent) > 0;
		}


		public async Task<Tuple<int, string, string, string>> GetAboutUsAsync(int idAppUser)
		{
			var result = await _contentManagementDAL.GetAboutUsAsync(idAppUser);
			return new Tuple<int, string, string, string>(
				result?.IdWebsite ?? -1, result?.Title, result?.Text, result?.BackGroundImageURL);
		}

		public async Task<bool> SetAboutUsAsync(int idAppUser, string title, string text, string backgroundImageUrl)
			=> await _contentManagementDAL.SetAboutUsAsync(idAppUser, new AboutUsInfo
			{
				Title = title,
				Text = text,
				BackGroundImageURL = backgroundImageUrl
			}) > 0;
	}
}
