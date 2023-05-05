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


		public async Task<string> GetNavigationAsync(string adminApiUrl, ApplicationUser appUser)
		{
			var result = await _navigationManagementDAL.GetNavigationAsync(appUser.IdAppUser);
			return string.IsNullOrWhiteSpace(result)
				? await GetDefaultLinksFromAdminApiAsync(adminApiUrl, appUser)
				: result;
		}

		private async Task<string> GetDefaultLinksFromAdminApiAsync(string adminApiUrl, ApplicationUser appUser)
		{
			var navigationLinksArray = (await _adminToolBL.GetPremiumAgentWebsiteFromAffinityAsync(adminApiUrl,
				appUser.CurrentContext.IdAccountGroup, appUser.CurrentContext.IdAgent))?.links;

			return navigationLinksArray == null
				? null
				: new JSSerializer().Serialize(await ProcessDefaultNavigationLinks(navigationLinksArray));
		}

		/// <summary>
		/// Add Location Name and IdRegion based on SEO Path to all "location" type nodes
		/// </summary>
		/// <param name="navigationLinksArray"></param>
		/// <returns></returns>
		private async Task<NavigationLinks[]> ProcessDefaultNavigationLinks(NavigationLinks[] navigationLinksArray)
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
