using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using System.Collections.Generic;
using System.Threading.Tasks;
using Press = Gabriels.CRM.BusinessLayer.Entities.AgentWebsite.Press;
using Testimonial = Gabriels.CRM.BusinessLayer.Entities.AgentWebsite.Testimonial;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public interface INavigationManagementBL
	{
		Task<bool> AreServiceAreaNodesValidAsync(int idAppUser);

		Task<IEnumerable<ServiceArea>> GetServiceAreasAsync(int idAppUser);


		Task<string> GetNavigationAsync(string adminApiUrl, ApplicationUser appUser);

        Task<string> GetAgentDefaultNavigationAsync(ApplicationUser appUser);

        Task<string> GetBrokersDefaultNavigationAsync(ApplicationUser appUser);

        Task<bool> SaveNavigationAsync(int idAppUser, string currentPages);

		Task<bool> TryGetAndSaveNavigationAsync(string adminAPIUrl, ApplicationUser appUser);


		Task<IEnumerable<Testimonial>> GetTestimonialsAsync(int idAppUser, int? testimonialId);

		Task<bool> SaveTestimonialAsync(int idAppUser, Testimonial testimonial);

		Task<bool> RemoveTestimonialAsync(int idAppUser, int testimonialId);


		Task<IEnumerable<Press>> GetPressAsync(int idAppUser, int? pressId);

		Task<bool> SavePressAsync(int idAppUser, Press press);

		Task<bool> RemovePressAsync(int idAppUser, int pressId);


		Task<IEnumerable<CustomPage>> GetCustomPageAsync(int idAppUser, int? pageId, bool isAgent = true);

		Task<CustomPage> SaveCustomPageWithResponseAsync(int idAppUser, CustomPage customPage, bool isAgent = true);

		Task<bool> SaveCustomPageAsync(int idAppUser, CustomPage customPage, bool isAgent = true);

		Task<bool> SaveAllCustomPagesAsync(int idAppUser, List<CustomPage> customPages, bool isAgent = true);

		Task<bool> RemoveCustomPageAsync(int idAppUser, int pageId, bool isAgent = true);

		Task<bool> EnableCustomPageAsync(int idAppUser, int pageId, bool enable);

		Task<string> GetCustomPageMetaAsync(int idAppUser, int pageId);

		Task<bool> SetCustomPageMetaAsync(int idAppUser, int pageId, string meta);


		Task<IEnumerable<VendorPage>> GetVendorPagesAsync(int idAppUser, int? idSource = null, bool isAgent = true);

		Task<IEnumerable<VendorPageSource>> GetLibrarySourcesAsync(int idAppUser, bool isAgent = true);
	}
}
