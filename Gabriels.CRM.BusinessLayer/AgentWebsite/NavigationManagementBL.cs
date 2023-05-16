using Gabriels.CRM.BusinessLayer.Account.AdminTool;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.DXServiceProxy;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Account.AdminTool;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.Common.Serialization;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Press = Gabriels.CRM.BusinessLayer.Entities.AgentWebsite.Press;
using Testimonial = Gabriels.CRM.BusinessLayer.Entities.AgentWebsite.Testimonial;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public class NavigationManagementBL : BaseBL, INavigationManagementBL
	{
		private readonly IAdminToolBL _adminToolBL;

		private readonly INavigationManagementDAL _navigationManagementDAL;

		private readonly IDXServiceProxyBL _dxServiceProxyBL;

		public NavigationManagementBL(IAdminToolBL adminToolBL, INavigationManagementDAL navigationManagementDAL,
			IDXServiceProxyBL dxServiceProxyBL)
		{
			_adminToolBL = adminToolBL;
			_navigationManagementDAL = navigationManagementDAL;
			_dxServiceProxyBL = dxServiceProxyBL;
		}

		/// <summary>
		/// Get current service areas for AppUser's Id
		/// </summary>
		/// <param name="idAppUser"></param>
		/// <returns></returns>
		public async Task<IEnumerable<ServiceArea>> GetServiceAreasAsync(int idAppUser)
		{
			var result = await _navigationManagementDAL.GetServiceAreasAsync(idAppUser);
			return Mapper.Map<IEnumerable<ServiceArea>>(result);
		}

		/// <summary>
		/// Get the navigation links for the Agent Website - Page Manager
		/// </summary>
		/// <param name="adminApiUrl"></param>
		/// <param name="appUser"></param>
		/// <returns></returns>
		public async Task<string> GetNavigationAsync(string adminApiUrl, ApplicationUser appUser)
		{
			// get latest navigation from Velocity DB
			var result = await _navigationManagementDAL.GetNavigationAsync(appUser.IdAppUser);
			if (!string.IsNullOrWhiteSpace(result))
			{
				// if navigation is available on Velocity DB, check if Service Area was changed recently
				if (await AreServiceAreaNodesValidAsync(appUser.IdAppUser))
				{
					// if Service Area was already processed and saved, return links
					return result;
				}

				// if Service Area was recently changed, but wasn't processed in Navigation Data, it's time for that
				var processedNavigationLinks = await ProcessServiceAreaNodesAsync(adminApiUrl, appUser, result);
				if (!string.IsNullOrWhiteSpace(processedNavigationLinks))
				{
					// if Service Area processing is successful, save it and return it to UI
					await SaveNavigationAsync(appUser.IdAppUser, processedNavigationLinks);
					return processedNavigationLinks;
				}
				// else (Service Area processing was not successful), fall to default Navigation Data links from Admin API
			}

			// if not available or can't process data correctly, return default Navigation Data links from Admin API
			return new JSSerializer().Serialize(await GetCorrectDefaultNavigationDataLinksFromAffinityAsync(
				adminApiUrl, appUser));
		}

		/// <summary>
		/// If Service Area was recently changed, but wasn't processed in Navigation Data
		/// it's time for that!
		/// </summary>
		/// <param name="adminApiUrl"></param>
		/// <param name="appUser"></param>
		/// <param name="result"></param>
		/// <returns></returns>
		private async Task<string> ProcessServiceAreaNodesAsync(string adminApiUrl, ApplicationUser appUser,
			string result)
		{
			var navigationLinksArray = new JSSerializer().Deserialize<NavigationLinks[]>(result).ToList();
			if (!navigationLinksArray.Any() ||
			    await AreServiceAreasEqualToNavigationOnes(appUser.IdAppUser, navigationLinksArray))
			{
				return result;
			}

			// get default navigation data from Admin API with updated service area nodes
			var defaultNavigationLinksArray = (await GetCorrectDefaultNavigationDataLinksFromAffinityAsync(
				adminApiUrl, appUser)).ToList();
			if (defaultNavigationLinksArray.Any())
			{
				// replace old service area nodes with update service area nodes from Admin API
				navigationLinksArray = UpdateOldServiceAreaNodesWithNewOnes(
					navigationLinksArray, defaultNavigationLinksArray).ToList();
				navigationLinksArray = UpdateOldServiceAreaNodesWithNewOnes(
					navigationLinksArray, defaultNavigationLinksArray, "RENTALS").ToList();

			}

			return new JSSerializer().Serialize(navigationLinksArray);
		}

		private static IEnumerable<NavigationLinks> UpdateOldServiceAreaNodesWithNewOnes(
			IList<NavigationLinks> navigationLinksArray, IList<NavigationLinks> defaultNavigationLinksArray,
			string parentLinkName = "SALES")
		{
			if (navigationLinksArray?.Any() != true)
			{
				return defaultNavigationLinksArray?.Any() != true ? null : defaultNavigationLinksArray;
			}

			var defaultLinks = GetDefaultServiceAreaNavigationLinks(defaultNavigationLinksArray, parentLinkName);
			return ReplaceOldServiceAreaNodesWithNewOnes(navigationLinksArray, defaultLinks, parentLinkName);
		}

		private static IEnumerable<NavigationLinks> ReplaceOldServiceAreaNodesWithNewOnes(
			IList<NavigationLinks> navigationLinksArray, IList<SubMenuLinks> defaultSalesServiceAreaNavigationLinks,
			string parentLinkName)
		{
			if (navigationLinksArray?.Any() != true)
			{
				return navigationLinksArray;
			}

			foreach (var navLink in navigationLinksArray.Where(nl =>
				         string.Equals(nl.name, parentLinkName, StringComparison.InvariantCultureIgnoreCase)))
			{
				// get all nodes except service area ones
				var nonServiceAreaLinks = new List<SubMenuLinks>();
				nonServiceAreaLinks.AddRange(navLink.childs.Where(nlc => !nlc.IsServiceArea));

				// create a new sub-menu list with the default Service Area nodes followed by the existent non-service-area ones.
				var newSubMenuLinks = new List<SubMenuLinks>(defaultSalesServiceAreaNavigationLinks);
				newSubMenuLinks.AddRange(nonServiceAreaLinks);

				navLink.childs = newSubMenuLinks.ToArray();
			}

			return navigationLinksArray;
		}

		private static IList<SubMenuLinks> GetDefaultServiceAreaNavigationLinks(
			IEnumerable<NavigationLinks> navigationLinksArray, string parentLinkName)
		{
			var newLinks = new List<SubMenuLinks>();
			foreach (var navLink in navigationLinksArray)
			{
				if (string.Equals(navLink.name, parentLinkName, StringComparison.InvariantCultureIgnoreCase))
				{
					newLinks.AddRange(navLink.childs.Where(nlc =>
						nlc.type == "location" && nlc.IsServiceArea && nlc.ServiceAreaNumber.HasValue &&
						nlc.IdRegion != 0 && !string.IsNullOrWhiteSpace(nlc.locationName)));
				}
			}

			return newLinks;
		}

		private async Task<bool> AreServiceAreasEqualToNavigationOnes(int idAppUser,
			IEnumerable<NavigationLinks> navigationLinksArray)
		{
			// get user's current Service Areas
			var serviceAreas = (await GetServiceAreasAsync(idAppUser)).ToList();

			// compare user's current Service Areas with the nodes of type service areas
			foreach (var navLink in navigationLinksArray.Where(nl => nl.name == "SALES" || nl.name == "RENTALS"))
			{
				// get only SALES and RENTALS' children of "location" type that are Service Area nodes
				var serviceAreaChildrenNodes = navLink.childs.Where(nlc =>
					nlc.type == "location" && nlc.IsServiceArea && nlc.ServiceAreaNumber.HasValue).ToList();

				// if the number of Service Area nodes is different, then something is definitely different
				if (serviceAreas.Count != serviceAreaChildrenNodes.Count)
				{
					return false;
				}

				foreach (var navLinkChild in serviceAreaChildrenNodes)
				{
					var childServiceAreaNumber = navLinkChild.ServiceAreaNumber ?? 0;
					// normal side by side comparision
					if (childServiceAreaNumber > 0 && navLinkChild.IdRegion != 0 &&
					    serviceAreas[childServiceAreaNumber - 1].IdRegion !=
					    navLinkChild.IdRegion.ToString(Thread.CurrentThread.CurrentCulture))
					{
						return false;
					}
				}
			}

			return true;
		}

		/// <summary>
		/// return default Navigation Data links from Admin API with processed seo for location nodes
		/// </summary>
		/// <param name="adminApiUrl"></param>
		/// <param name="appUser"></param>
		/// <returns></returns>
		private async Task<IEnumerable<NavigationLinks>> GetCorrectDefaultNavigationDataLinksFromAffinityAsync(
			string adminApiUrl, ApplicationUser appUser)
		{
			var navigationLinksArray = (await _adminToolBL.GetDefaultNavigationDataLinksFromAffinityAsync(adminApiUrl,
				appUser.CurrentContext.IdAccountGroup, appUser.CurrentContext.IdAgent));
			return await ProcessDefaultNavigationLinks(navigationLinksArray);
		}

		/// <summary>
		/// Add Location Name and IdRegion based on SEO Path to all "location" type nodes
		/// </summary>
		/// <param name="navigationLinksArray"></param>
		/// <returns></returns>
		private async Task<IEnumerable<NavigationLinks>> ProcessDefaultNavigationLinks(
			IList<NavigationLinks> navigationLinksArray)
		{
			if (navigationLinksArray?.Any() != true)
			{
				return null;
			}

			foreach (var navLink in navigationLinksArray)
			{
				if (navLink.type == "location")
				{
					var region = await _dxServiceProxyBL.GetFirstRegionBySeoPathsAsync(navLink.seopath);
					if (region != null)
					{
						navLink.locationName = region.SuggestFull;
						navLink.IdRegion = region.IdRegion;
					}
				}

				foreach (var navLinkChild in navLink.childs.Where(nlc => nlc.type == "location"))
				{
					var childRegion = await _dxServiceProxyBL.GetFirstRegionBySeoPathsAsync(navLinkChild.seopath);
					if (childRegion == null)
					{
						continue;
					}

					navLinkChild.IdRegion = childRegion.IdRegion;
					navLinkChild.locationName = childRegion.SuggestFull;
					
					switch (navLink.name)
					{
						case "SALES":
						{
							navLinkChild.seopath = $"sales/{navLinkChild.seopath}";
							navLinkChild.url = $"sales/{navLinkChild.url}";
							break;
						}
						case "RENTALS":
						{
							navLinkChild.seopath = $"rentals/{navLinkChild.seopath}";
							navLinkChild.url = $"rentals/{navLinkChild.url}";
							break;
						}
					}
				}
			}

			return navigationLinksArray;
		}

		/// <summary>
		/// if navigation is available on Velocity DB, check if Service Area was changed recently
		/// </summary>
		/// <param name="idAppUser"></param>
		/// <returns></returns>
		private async Task<bool> AreServiceAreaNodesValidAsync(int idAppUser)
			=> (await _navigationManagementDAL.AreServiceAreaNodesValidAsync(idAppUser) ?? 0) != 0;


		public async Task<bool> SaveNavigationAsync(int idAppUser, string currentPages)
			=> await _navigationManagementDAL.SaveNavigationAsync(idAppUser, currentPages) > 0;


		public async Task<IEnumerable<Testimonial>> GetTestimonialsAsync(int idAppUser, int? testimonialId)
		{
			var result = await _navigationManagementDAL.GetTestimonialsAsync(idAppUser, testimonialId);
			return Mapper.Map<IEnumerable<Testimonial>>(result);
		}

		public async Task<bool> SaveTestimonialAsync(int idAppUser, Testimonial testimonial)
		{
			var testimonialInfo = Mapper.Map<TestimonialInfo>(testimonial);
			return await _navigationManagementDAL.SaveTestimonialAsync(idAppUser, testimonialInfo) > 0;
		}

		public async Task<bool> RemoveTestimonialAsync(int idAppUser, int testimonialId)
			=> await _navigationManagementDAL.RemoveTestimonialAsync(idAppUser, testimonialId) > 0;


		public async Task<IEnumerable<Press>> GetPressAsync(int idAppUser, int? pressId)
		{
			var result = await _navigationManagementDAL.GetPressAsync(idAppUser, pressId);
			return Mapper.Map<IEnumerable<Press>>(result);
		}

		public async Task<bool> SavePressAsync(int idAppUser, Press press)
		{
			var pressInfo = Mapper.Map<PressInfo>(press);
			return await _navigationManagementDAL.SavePressAsync(idAppUser, pressInfo) > 0;
		}

		public async Task<bool> RemovePressAsync(int idAppUser, int pressId)
			=> await _navigationManagementDAL.RemovePressAsync(idAppUser, pressId) > 0;


		public async Task<IEnumerable<CustomPage>> GetCustomPageAsync(int idAppUser, int? pageId)
		{
			var result = await _navigationManagementDAL.GetCustomPageAsync(idAppUser, pageId);
			return Mapper.Map<IEnumerable<CustomPage>>(result);
		}

		public async Task<bool> SaveCustomPageAsync(int idAppUser, CustomPage customPage)
		{
			var customPageInfo = Mapper.Map<CustomPageInfo>(customPage);
			return await _navigationManagementDAL.SaveCustomPageAsync(idAppUser, customPageInfo) > 0;
		}
	}
}
