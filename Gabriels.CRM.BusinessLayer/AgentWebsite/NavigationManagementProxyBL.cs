using Gabriels.CRM.BusinessLayer.Account.AdminTool;
using Gabriels.CRM.BusinessLayer.DXServiceProxy;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Account.AdminTool;
using Gabriels.CRM.Common.Serialization;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public partial class NavigationManagementBL
	{
		private readonly IAdminToolBL _adminToolBL;

		private readonly IDXServiceProxyBL _dxServiceProxyBL;

		#region Admin Tool Helper

		/// <summary>
		/// return default Navigation Data links from Admin API with processed seo for location nodes
		/// <remarks>Uses _dxServiceProxyBL</remarks>
		/// <remarks>Uses _adminToolBL</remarks>
		/// </summary>
		/// <param name="adminApiUrl"></param>
		/// <param name="appUser"></param>
		/// <returns></returns>
		private async Task<IEnumerable<NavigationLinks>> GetCorrectDefaultNavigationDataLinksFromAffinityAsync(
			string adminApiUrl, ApplicationUser appUser)
		{
			var navigationLinksArray = (await _adminToolBL.GetDefaultNavigationDataLinksFromAffinityAsync(
				adminApiUrl, appUser.CurrentContext.IdAccountGroup, appUser.CurrentContext.IdAgent));
			return await CorrectDefaultNavigationLinksAsync(navigationLinksArray);
		}

		#endregion Admin Tool Helper

		#region DX Service Provider Helper

		/// <summary>
		/// Add Location Name and IdRegion based on SEO Path to all "location" type nodes
		/// <remarks>Uses _dxServiceProxyBL</remarks>
		/// </summary>
		/// <param name="navigationLinksArray"></param>
		/// <returns></returns>
		private async Task<IEnumerable<NavigationLinks>> CorrectDefaultNavigationLinksAsync(
			IList<NavigationLinks> navigationLinksArray)
		{
			if (navigationLinksArray?.Any() != true)
			{
				return navigationLinksArray;
			}

			foreach (var navLink in navigationLinksArray)
			{
				if (navLink.type == "location")
				{
					//// make every location editable 
					//navLink.editable = true;

					var region = await _dxServiceProxyBL.GetFirstRegionBySeoPathsAsync(CleanupChannelNamePrefixesForLocationLinks(navLink.url));
					if (region != null)
					{
						navLink.locationName = region.SuggestFull?.Replace($", {region.CountryAbbreviation}", "");
						navLink.IdRegion = region.IdRegion;

						// make location look like the one coming from suggest location
						navLink.location = !string.IsNullOrWhiteSpace(region.IdRegionsFull) &&
						                   !string.IsNullOrWhiteSpace(region.SuggestFull)
							? $"{region.IdRegionsFull}|{region.SuggestFull}"
							: region.SeoPath;
					}
				}

				foreach (var navLinkChild in navLink.childs.Where(nlc => nlc.type == "location"))
				{
					// make every location editable 
					navLinkChild.editable = true;

					var childRegion = await _dxServiceProxyBL.GetFirstRegionBySeoPathsAsync(CleanupChannelNamePrefixesForLocationLinks(navLinkChild.url));
					if (childRegion == null)
					{
						continue;
					}

					navLinkChild.locationName = childRegion.SuggestFull?.Replace($", {childRegion.CountryAbbreviation}", "");
					navLinkChild.IdRegion = childRegion.IdRegion;

					// make location look like the one coming from suggest location
					navLinkChild.location = !string.IsNullOrWhiteSpace(childRegion.IdRegionsFull) &&
					                        !string.IsNullOrWhiteSpace(childRegion.SuggestFull)
						? $"{childRegion.IdRegionsFull}|{childRegion.SuggestFull}"
						: childRegion.SeoPath;

					#region this code should be removed permanently after validation, since Admin API is working correctly since today

					////TODO: this is temporarily commented, to check if Admin API is working correctly
					////navLinkChild.seopath = CleanupChannelNamePrefixesForLocationLinks(navLinkChild.seopath);
					//navLinkChild.url = CleanupChannelNamePrefixesForLocationLinks(navLinkChild.url);

					//switch (navLink.name)
					//{
					//	case "SALES":
					//	{
					//		if (!navLinkChild.url.StartsWith("sales/"))
					//		{
					//			//TODO: this is temporarily commented, to check if Admin API is working correctly
					//			//navLinkChild.seopath = $"sales/{navLinkChild.seopath}";
					//			navLinkChild.url = $"sales/{navLinkChild.url}";
					//		}

					//		break;
					//	}
					//	case "RENTALS":
					//	{
					//		if (!navLinkChild.url.StartsWith("rentals/"))
					//		{
					//			//TODO: this is temporarily commented, to check if Admin API is working correctly
					//			//navLinkChild.seopath = $"rentals/{navLinkChild.seopath}";
					//			navLinkChild.url = $"rentals/{navLinkChild.url}";
					//		}

					//		break;
					//	}
					//}

					#endregion this code should be removed permanently after validation, since Admin API is working correctly since today
				}
			}

			return navigationLinksArray;
		}

		/// <summary>
		/// Adds SeoPath and Url and Location to the Service Area nodes, based on the saved IdRegion
		/// <remarks>Uses _dxServiceProxyBL</remarks>
		/// </summary>
		/// <param name="serviceAreaNavigationLinks"></param>
		/// <returns></returns>
		private async Task CorrectServiceAreaNavigationLinksAsync(IEnumerable<SubMenuLinks> serviceAreaNavigationLinks)
		{
			foreach (var link in serviceAreaNavigationLinks.Where(nl => nl.type == "location"))
			{
				var region = await _dxServiceProxyBL.GetFirstRegionByRegionIdAsync(link.IdRegion);
				if (region != null)
				{
					link.name = region.SuggestFull?.Replace($", {region.CountryAbbreviation}", "");
					link.locationName = region.SuggestFull?.Replace($", {region.CountryAbbreviation}", "");
					link.seopath = region.SeoPath;
					link.url = region.SeoPath;
				}
			}
		}

		#endregion DX Service Provider Helper

		/// <summary>
		/// If Service Area was recently changed, but wasn't processed in Navigation Data
		/// it's time for that!
		/// </summary>
		/// <param name="idAppUser"></param>
		/// <param name="result"></param>
		/// <returns></returns>
		private async Task<string> ValidateServiceAreaNodesInNavigationLinksAsync(int idAppUser, string result)
		{
			var mainLinks = new JSSerializer().Deserialize<NavigationLinks[]>(result).ToList();
			if (!mainLinks.Any())
			{
				return result;
			}

			// get user's current Service Areas
			var currentServiceAreas = (await GetServiceAreasAsync(idAppUser)).ToList();
			if (AreServiceAreasEqualToTheNavigationOnes(currentServiceAreas, mainLinks))
			{
				return result;
			}

			// create NavigationLinks Service Area nodes from current Service Area list
			var currentServiceAreaLinks = Mapper.Map<List<SubMenuLinks>>(currentServiceAreas);
			if (currentServiceAreaLinks.Any())
			{
				await CorrectServiceAreaNavigationLinksAsync(currentServiceAreaLinks);

				// replace old service area nodes with new service area nodes
				mainLinks = RefreshServiceAreaNodes(mainLinks, currentServiceAreaLinks, "SALES").ToList();
				mainLinks = RefreshServiceAreaNodes(mainLinks, currentServiceAreaLinks, "RENTALS").ToList();
			}

			return new JSSerializer().Serialize(mainLinks);
		}
	}
}
