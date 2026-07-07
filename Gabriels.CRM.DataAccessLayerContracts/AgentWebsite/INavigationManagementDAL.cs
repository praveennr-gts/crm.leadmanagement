using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.AgentWebsite
{
	public interface INavigationManagementDAL
	{
		Task<string> GetNavigationAsync(int idAppUser);

		Task<int?> AreServiceAreaNodesValidAsync(int idAppUser);

		Task<IEnumerable<ServiceAreaInfo>> GetServiceAreasAsync(int idAppUser);

		Task<string> GetBrokersDefaultNavigationAsync(int idAppUser);

        Task<string> GetAgentDefaultNavigationAsync(int idAppUser);

        Task<int> SaveNavigationAsync(int idAppUser, string currentPages);


		Task<IEnumerable<TestimonialInfo>> GetTestimonialsAsync(int idAppUser, int? testimonialId);

		Task<int> SaveTestimonialAsync(int idAppUser, TestimonialInfo testimonialInfo);

		Task<int> RemoveTestimonialAsync(int idAppUser, int testimonialId);


		Task<IEnumerable<PressInfo>> GetPressAsync(int idAppUser, int? pressId);

		Task<int> SavePressAsync(int idAppUser, PressInfo pressInfo);

		Task<int> RemovePressAsync(int idAppUser, int pressId);


		Task<IEnumerable<CustomPageInfo>> GetCustomPageAsync(int idAppUser, int? pageId, bool isAgent = true);

		Task<CustomPageInfo> SaveCustomPageWithResponseAsync(int idAppUser, CustomPageInfo customPageInfo, bool isAgent = true);

		Task<int> SaveCustomPageAsync(int idAppUser, CustomPageInfo customPageInfo, bool isAgent = true);

		Task<int> SaveAllCustomPagesAsync(int idAppUser, List<CustomPageInfo> customPagesInfo, bool isAgent = true);

		Task<int> RemoveCustomPageAsync(int idAppUser, int pageId, bool isAgent = true);

		Task<int> EnableCustomPageAsync(int idAppUser, int pageId, bool enable);

		Task<string> GetCustomPageMetaAsync(int idAppUser, int pageId);

		Task<int> SetCustomPageMetaAsync(int idAppUser, int pageId, string meta);


		Task<IEnumerable<VendorPageInfo>> GetVendorPagesAsync(int idAppUser, int? idSource = null, bool isAgent = true);

		Task<IEnumerable<VendorPageSourceInfo>> GetLibrarySourcesAsync(int idAppUser, bool isAgent = true);
	}
}
