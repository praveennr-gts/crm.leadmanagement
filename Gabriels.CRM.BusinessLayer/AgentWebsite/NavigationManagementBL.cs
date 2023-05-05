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
			if (!string.IsNullOrWhiteSpace(result))
			{
				if (await _navigationManagementDAL.AreServiceAreaNodesValidAsync(appUser.IdAppUser))
				{
					return result;
				}

				var newResult = await ProcessServiceAreaNodesAsync(adminApiUrl, appUser, result);
				if (!string.IsNullOrWhiteSpace(newResult))
				{
					return newResult;
				}
			}

			var navigationLinksArray = (await _adminToolBL.GetPremiumAgentWebsiteFromAffinityAsync(
				adminApiUrl, appUser.CurrentContext.IdAccountGroup, appUser.CurrentContext.IdAgent))?.links;
			if (navigationLinksArray == null)
			{
				return null;
			}


			foreach (var navLink in navigationLinksArray)
			{
				if (string.CompareOrdinal(navLink.type, "location") == 0 && !string.IsNullOrWhiteSpace(navLink.seopath))
				{
					var region = (await _dxServiceProxyBL.GetRegionsBySeoPathsAsync(new[] { navLink.seopath })).FirstOrDefault();
					if (region != null)
					{
						navLink.locationName = region.SuggestFull;
						navLink.IdRegion = region.IdRegion;
					}
				}

				foreach (var navLinkChild in navLink.childs)
				{
					if (string.CompareOrdinal(navLinkChild.type, "location") == 0 && !string.IsNullOrWhiteSpace(navLinkChild.seopath))
					{
						var childRegion = (await _dxServiceProxyBL.GetRegionsBySeoPathsAsync(
							new[] { navLinkChild.seopath })).FirstOrDefault();
						if (childRegion != null)
						{
							navLinkChild.locationName = childRegion.SuggestFull;
							navLinkChild.IdRegion = childRegion.IdRegion;
						}
					}
				}
			}

			return new JSSerializer().Serialize(navigationLinksArray);
		}

		private async Task<string> ProcessServiceAreaNodesAsync(string adminApiUrl, ApplicationUser appUser, string result)
		{
			var navigationLinksArray = new JSSerializer().Deserialize<NavigationLinks[]>(result);
			if (navigationLinksArray == null || navigationLinksArray.Any())
			{
				return null;
			}

			// get current service areas for idAppUser
			var serviceAreaInfos = (await _navigationManagementDAL.GetServiceAreasAsync(appUser.IdAppUser)).ToList();
			var serviceAreas = Mapper.Map<List<ServiceArea>>(serviceAreaInfos);

			// compare service areas with service area nodes
			var areEqual = true;
			foreach (var navLink in navigationLinksArray)
			{
				if (navLink != null && (navLink.IsServiceArea && navLink.ServiceAreaNumber.HasValue &&
				                        string.CompareOrdinal(navLink.IdRegion.ToString(),
					                        serviceAreas[navLink.ServiceAreaNumber.Value - 1].IdRegion) != 0 ||
				                        (from navLinkChild in navLink.childs.Where(
						                        nlc => string.CompareOrdinal(nlc.type, "location") == 0)
					                        where navLinkChild.IsServiceArea &&
					                              navLinkChild.ServiceAreaNumber.HasValue &&
					                              string.CompareOrdinal(navLinkChild.IdRegion.ToString(),
						                              serviceAreas[navLinkChild.ServiceAreaNumber.Value - 1]
							                              .IdRegion) != 0
					                        select new { }).Any()))
				{
					areEqual = false;
					break;
				}
			}

			if (areEqual)
			{
				return result;
			}

			// get default navigation data from Admin API with updated service area nodes
			var defaultNavigationLinksArray = (await _adminToolBL.GetDefaultNavigationDataFromAffinityAsync(
				adminApiUrl, appUser.CurrentContext.IdAccountGroup, appUser.CurrentContext.IdAgent));
			if (defaultNavigationLinksArray == null)
			{
				// ??
			}

			// replace old service area nodes with update service area nodes from Admin API

			return new JSSerializer().Serialize(navigationLinksArray);
		}

		public async Task<bool> SaveNavigationAsync(int idAppUser, string currentPages)
		{
			return await _navigationManagementDAL.SaveNavigationAsync(idAppUser, currentPages) > 0;
		}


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
		{
			return await _navigationManagementDAL.RemoveTestimonialAsync(idAppUser, testimonialId) > 0;
		}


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
		{
			return await _navigationManagementDAL.RemovePressAsync(idAppUser, pressId) > 0;
		}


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
