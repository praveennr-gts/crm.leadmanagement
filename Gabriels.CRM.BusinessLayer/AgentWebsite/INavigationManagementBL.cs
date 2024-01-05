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


		Task<string> GetNavigationAsync(string adminApiUrl, ApplicationUser idAppUser);

		Task<bool> SaveNavigationAsync(int idAppUser, string currentPages);


		Task<IEnumerable<Testimonial>> GetTestimonialsAsync(int idAppUser, int? testimonialId);

		Task<bool> SaveTestimonialAsync(int idAppUser, Testimonial testimonial);

		Task<bool> RemoveTestimonialAsync(int idAppUser, int testimonialId);


		Task<IEnumerable<Press>> GetPressAsync(int idAppUser, int? pressId);

		Task<bool> SavePressAsync(int idAppUser, Press press);

		Task<bool> RemovePressAsync(int idAppUser, int pressId);


		Task<IEnumerable<CustomPage>> GetCustomPageAsync(int idAppUser, int? pageId);

		Task<bool> SaveCustomPageAsync(int idAppUser, CustomPage customPage);

		Task<bool> SaveAllCustomPagesAsync(int idAppUser, List<CustomPage> customPages);

		Task<bool> RemoveCustomPageAsync(int idAppUser, int pageId);


		Task<IEnumerable<VendorPage>> GetVendorPagesAsync(int idAppUser, int? idSource = null);

		Task<IEnumerable<VendorPageSource>> GetLibrarySourcesAsync(int idAppUser);
	}
}
