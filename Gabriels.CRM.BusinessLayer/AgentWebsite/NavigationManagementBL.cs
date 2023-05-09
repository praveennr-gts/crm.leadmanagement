using Gabriels.CRM.BusinessLayer.Account.AdminTool;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.DXServiceProxy;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Account.AdminTool;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.DX;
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

		public NavigationManagementBL(IAdminToolBL adminToolBL, INavigationManagementDAL navigationManagementDAL, IDXServiceProxyBL dxServiceProxyBL)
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
				if (await _navigationManagementDAL.AreServiceAreaNodesValidAsync(appUser.IdAppUser))
				{
					// if Service Area was already processed and saved, return links
					return result;
				}
				else
				{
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
			}

			// if not available or can't process data correctly, return default Navigation Data links from Admin API
			return new JSSerializer().Serialize(await GetDefaultLinksAsync(adminApiUrl, appUser));
		}

		private async Task<string> ProcessServiceAreaNodesAsync(string adminApiUrl, ApplicationUser appUser, string result)
		{
			var navigationLinksArray = new JSSerializer().Deserialize<NavigationLinks[]>(result).ToList();
			if (navigationLinksArray.Any() != true ||
			    await AreServiceAreasEqualToNavigationOnes(appUser.IdAppUser, navigationLinksArray))
			{
				return result;
			}

			// get default navigation data from Admin API with updated service area nodes
			var defaultNavigationLinksArray = (await GetDefaultLinksAsync(adminApiUrl, appUser)).ToList();
			if (defaultNavigationLinksArray.Any())
			{
				// replace old service area nodes with update service area nodes from Admin API
				navigationLinksArray = UpdateOldServiceAreaNodesWithNewOnes(navigationLinksArray, defaultNavigationLinksArray).ToList();
				navigationLinksArray = UpdateOldServiceAreaNodesWithNewOnes(navigationLinksArray, defaultNavigationLinksArray, "RENTALS").ToList();

			}

			return new JSSerializer().Serialize(navigationLinksArray);
		}

		private IEnumerable<NavigationLinks> UpdateOldServiceAreaNodesWithNewOnes(IEnumerable<NavigationLinks> navigationLinksArray,
			IEnumerable<NavigationLinks> defaultNavigationLinksArray, string parentLinkName = "SALES")
		{
			if (navigationLinksArray?.Any() != true)
			{
				return defaultNavigationLinksArray?.Any() != true ? null : defaultNavigationLinksArray;
			}
			
			var defaultSalesServiceAreaNavigationLinks = GetDefaultServiceAreaNavigationLinks(defaultNavigationLinksArray, parentLinkName);
			return ReplaceOldServiceAreaNodesWithNewOnes(navigationLinksArray, defaultSalesServiceAreaNavigationLinks, parentLinkName);
		}

		private IEnumerable<NavigationLinks> ReplaceOldServiceAreaNodesWithNewOnes(
			IEnumerable<NavigationLinks> navigationLinksArray,
			IEnumerable<SubMenuLinks> defaultSalesServiceAreaNavigationLinks, string parentLinkName)
		{
			throw new NotImplementedException();
		}

		private IEnumerable<SubMenuLinks> GetDefaultServiceAreaNavigationLinks(IEnumerable<NavigationLinks> navigationLinksArray, string parentLinkName)
		{
			var newLinks = new List<SubMenuLinks>();
			foreach (var navLink in navigationLinksArray)
			{
				if (string.Equals(navLink.name, parentLinkName, StringComparison.InvariantCultureIgnoreCase))
				{
					newLinks.AddRange(navLink.childs.Where(nlc => string.CompareOrdinal(nlc.type, "location") == 0)
						.Where(navLinkChild => navLinkChild.IdRegion != 0 && !string.IsNullOrEmpty(navLinkChild.locationName)));
				}
			}

			return newLinks;
		}

		private async Task<bool> AreServiceAreasEqualToNavigationOnes(int idAppUser, IEnumerable<NavigationLinks> navigationLinksArray)
		{
			// get user's current Service Areas
			var serviceAreas = (await GetServiceAreasAsync(idAppUser)).ToList();

			// compare user's current Service Areas with the nodes of type service areas
			var areEqual = true;
			foreach (var navLink in navigationLinksArray)
			{
				var serviceAreaChildrenNodes =
					from navLinkChild in navLink.childs.Where(nlc => string.CompareOrdinal(nlc.type, "location") == 0)
					where navLinkChild.IsServiceArea && navLinkChild.ServiceAreaNumber.HasValue &&
					      string.CompareOrdinal(navLinkChild.IdRegion.ToString(Thread.CurrentThread.CurrentCulture),
						      serviceAreas[navLinkChild.ServiceAreaNumber.Value - 1].IdRegion) != 0
					select new { };
				var serviceAreaParentNodes = navLink.IsServiceArea && navLink.ServiceAreaNumber.HasValue &&
				                             string.CompareOrdinal(
					                             navLink.IdRegion.ToString(Thread.CurrentThread.CurrentCulture),
					                             serviceAreas[navLink.ServiceAreaNumber.Value - 1].IdRegion) != 0 ||
				                             serviceAreaChildrenNodes.Any();
				if (serviceAreaParentNodes)
				{
					areEqual = false;
					break;
				}
			}

			return areEqual;
		}
		
		private async Task<IEnumerable<NavigationLinks>> GetDefaultLinksAsync(string adminApiUrl, ApplicationUser appUser)
		{
			var navigationLinksArray = (await _adminToolBL.GetDefaultNavigationDataLinksFromAffinityAsync(adminApiUrl,
				appUser.CurrentContext.IdAccountGroup, appUser.CurrentContext.IdAgent));
			return navigationLinksArray == null ? null : await ProcessDefaultNavigationLinks(navigationLinksArray);
		}

		/// <summary>
		/// Add Location Name and IdRegion based on SEO Path to all "location" type nodes
		/// </summary>
		/// <param name="navigationLinksArray"></param>
		/// <returns></returns>
		private async Task<IEnumerable<NavigationLinks>> ProcessDefaultNavigationLinks(IEnumerable<NavigationLinks> navigationLinksArray)
		{
			foreach (var navLink in navigationLinksArray)
			{
				if (string.CompareOrdinal(navLink.type, "location") == 0)
				{
					var region = await GetRegionsBySeoPathsAsync(navLink.seopath);
					if (region != null)
					{
						navLink.locationName = region.SuggestFull;
						navLink.IdRegion = region.IdRegion;
					}
				}

				foreach (var navLinkChild in navLink.childs.Where(nlc =>
					         string.CompareOrdinal(nlc.type, "location") == 0))
				{
					var childRegion = await GetRegionsBySeoPathsAsync(navLinkChild.seopath);
					if (childRegion == null)
					{
						continue;
					}

					if (string.Equals(navLink.name, "SALES", StringComparison.InvariantCultureIgnoreCase))
					{
						navLinkChild.locationName = $"/sales{childRegion.SuggestFull}";
					}
					else if (string.Equals(navLink.name, "RENTALS", StringComparison.InvariantCultureIgnoreCase))
					{
						navLinkChild.locationName = $"/rentals{childRegion.SuggestFull}";
					}
					else
					{
						navLinkChild.locationName = childRegion.SuggestFull;
					}

					navLinkChild.IdRegion = childRegion.IdRegion;
				}
			}

			return navigationLinksArray;
		}

		private async Task<LocationSuggestResult> GetRegionsBySeoPathsAsync(string seoPath)
			=> string.IsNullOrWhiteSpace(seoPath)
				? null
				: (await _dxServiceProxyBL.GetRegionsBySeoPathsAsync(new[] { seoPath })).FirstOrDefault();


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
