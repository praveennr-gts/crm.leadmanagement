using Gabriels.CRM.BusinessLayer.Account.AdminTool;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.DXServiceProxy;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Common.Serialization;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Press = Gabriels.CRM.BusinessLayer.Entities.AgentWebsite.Press;
using Testimonial = Gabriels.CRM.BusinessLayer.Entities.AgentWebsite.Testimonial;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public partial class NavigationManagementBL : BaseBL, INavigationManagementBL
	{
		private readonly INavigationManagementDAL _navigationManagementDAL;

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
		/// if navigation is available on Velocity DB, check if Service Area was changed recently
		/// </summary>
		/// <param name="idAppUser"></param>
		/// <returns></returns>
		public async Task<bool> AreServiceAreaNodesValidAsync(int idAppUser)
			=> (await _navigationManagementDAL.AreServiceAreaNodesValidAsync(idAppUser) ?? 0) != 0;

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

			// Updated Page Manager for Broker Default Pagination
			if (!appUser.IsAgent)
			{
				return !string.IsNullOrWhiteSpace(result)
					? result
					/* if not available or can't process data correctly, return default Navigation Data links from Admin API */
					: await GetBrokersDefaultNavigationAsync(appUser);
			}

			// "Old" agent functionality for Page Manager
			if (!string.IsNullOrWhiteSpace(result))
			{
				// if navigation is available on Velocity DB, check if Service Area was changed recently
				// make sure the result is not the default one, if service area flag is null
				if (await AreServiceAreaNodesValidAsync(appUser.IdAppUser) || 
					string.Equals(result, await GetAgentDefaultNavigationAsync(appUser), StringComparison.Ordinal))
				{
					// if Service Area was already processed and saved, return links
					return result;
				}

				// if Service Area was recently changed, but wasn't processed in Navigation Data, it's time for that
				var processedNavigationLinks = await ValidateServiceAreaNodesInNavigationLinksAsync(
					appUser.IdAppUser, result);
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
		/// return default Navigation Data links FOR BROKERS from the Velocity DB with processed seo for location nodes
		/// <remarks>Uses _navigationManagementDAL</remarks>
		/// </summary>
		/// <param name="appUser"></param>
		/// <returns></returns>
		private async Task<string> GetBrokersDefaultNavigationAsync(ApplicationUser appUser)
		{
			return await _navigationManagementDAL.GetBrokersDefaultNavigationAsync(appUser.IdAppUser);
		}

        private async Task<string> GetAgentDefaultNavigationAsync(ApplicationUser appUser)
        {
            return await _navigationManagementDAL.GetAgentDefaultNavigationAsync(appUser.IdAppUser);
        }

        public async Task<bool> SaveNavigationAsync(int idAppUser, string currentPages)
			//=> await _navigationManagementDAL.SaveNavigationAsync(idAppUser, currentPages) > 0;
		{
			//TODO: this whole method is a temporary solution until the FE adds the prefixes on the FE!!
			if (string.IsNullOrWhiteSpace(currentPages))
			{
				// if not available or can't process data correctly, save whatever it is now
				return await _navigationManagementDAL.SaveNavigationAsync(idAppUser, currentPages) > 0;
			}

			// if navigation is present, check if there are non-ServiceArea nodes added and correct them
			var processedNavigationLinks = ValidateAndCorrectNonServiceAreaNodes(currentPages);
			if (!string.IsNullOrWhiteSpace(processedNavigationLinks))
			{
				// if non-Service Area processing is successful, save it and return true to UI
				return await _navigationManagementDAL.SaveNavigationAsync(idAppUser, processedNavigationLinks) > 0;
			}

			// else (non-Service Area node processing was not successful), fall to default save
			return await _navigationManagementDAL.SaveNavigationAsync(idAppUser, currentPages) > 0;
		}

		/// <summary>
		/// Try and get the navigation data from Velocity
		/// If not possible, get it from Affinity and save it to our DB
		/// </summary>
		/// <param name="adminApiUrl"></param>
		/// <param name="appUser"></param>
		/// <returns></returns>
		public async Task<bool> TryGetAndSaveNavigationAsync(string adminApiUrl, ApplicationUser appUser)
		{
			try
			{
				// get latest navigation from Velocity DB
				var velocityNavigationData = await _navigationManagementDAL.GetNavigationAsync(appUser.IdAppUser);
				if (!string.IsNullOrWhiteSpace(velocityNavigationData))
				{
					return true;
				}

				if (appUser.IsAgent)
				{
					// try and get default Navigation Data links from Admin API
					var result = new JSSerializer().Serialize(
						await GetCorrectDefaultNavigationDataLinksFromAffinityAsync(adminApiUrl, appUser));
					return await SaveNavigationAsync(appUser.IdAppUser, result);
				}
				else
				{
					// Updated Page Manager for Broker Default Pagination 
					var result = await GetBrokersDefaultNavigationAsync(appUser);
					return await _navigationManagementDAL.SaveNavigationAsync(appUser.IdAppUser, result) > 0;
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"{(appUser.IsAgent ? "Agent" : "Broker")} Website -- Page Manager -- Error saving default navigation data, on Affinity sync. ",
					ex));
			}

			return false;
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


		public async Task<IEnumerable<CustomPage>> GetCustomPageAsync(int idAppUser, int? pageId, bool isAgent = true)
		{
			var result = await _navigationManagementDAL.GetCustomPageAsync(idAppUser, pageId, isAgent);
			return Mapper.Map<IEnumerable<CustomPage>>(result);
		}

		public async Task<CustomPage> SaveCustomPageWithResponseAsync(int idAppUser, CustomPage customPage, bool isAgent = true)
		{
			var customPageInfo = Mapper.Map<CustomPageInfo>(customPage);
			var result = await _navigationManagementDAL.SaveCustomPageWithResponseAsync(idAppUser, customPageInfo, isAgent);
			return Mapper.Map<CustomPage>(result);
		}

		public async Task<bool> SaveCustomPageAsync(int idAppUser, CustomPage customPage, bool isAgent = true)
		{
			var customPageInfo = Mapper.Map<CustomPageInfo>(customPage);
			return await _navigationManagementDAL.SaveCustomPageAsync(idAppUser, customPageInfo, isAgent) > 0;
		}

		public async Task<bool> SaveAllCustomPagesAsync(
			int idAppUser, List<CustomPage> customPages, bool isAgent = true)
		{
			var customPagesInfo = Mapper.Map<List<CustomPageInfo>>(customPages);
			return await _navigationManagementDAL.SaveAllCustomPagesAsync(idAppUser, customPagesInfo, isAgent) > 0;
		}

		public async Task<bool> RemoveCustomPageAsync(int idAppUser, int pageId, bool isAgent = true)
			=> await _navigationManagementDAL.RemoveCustomPageAsync(idAppUser, pageId, isAgent) > 0;

		public async Task<bool> EnableCustomPageAsync(int idAppUser, int pageId, bool enable)
			=> await _navigationManagementDAL.EnableCustomPageAsync(idAppUser, pageId, enable) > 0;

		public async Task<string> GetCustomPageMetaAsync(int idAppUser, int pageId) 
			=> await _navigationManagementDAL.GetCustomPageMetaAsync(idAppUser, pageId);

		public async Task<bool> SetCustomPageMetaAsync(int idAppUser, int pageId, string meta)
			=> await _navigationManagementDAL.SetCustomPageMetaAsync(idAppUser, pageId, meta) > 0;


		public async Task<IEnumerable<VendorPage>> GetVendorPagesAsync(
			int idAppUser, int? idSource = null, bool isAgent = true)
		{
			var result = await _navigationManagementDAL.GetVendorPagesAsync(idAppUser, idSource, isAgent);
			return Mapper.Map<IEnumerable<VendorPage>>(result);
		}

		public async Task<IEnumerable<VendorPageSource>> GetLibrarySourcesAsync(int idAppUser, bool isAgent = true)
		{
			var result = await _navigationManagementDAL.GetLibrarySourcesAsync(idAppUser, isAgent);
			return Mapper.Map<IEnumerable<VendorPageSource>>(result);
		}
	}
}
