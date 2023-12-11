using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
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

		Task<int> SaveNavigationAsync(int idAppUser, string currentPages);

		
		Task<IEnumerable<TestimonialInfo>> GetTestimonialsAsync(int idAppUser, int? testimonialId);

		Task<int> SaveTestimonialAsync(int idAppUser, TestimonialInfo testimonialInfo);
		
		Task<int> RemoveTestimonialAsync(int idAppUser, int testimonialId);
		

		Task<IEnumerable<PressInfo>> GetPressAsync(int idAppUser, int? pressId);
		
		Task<int> SavePressAsync(int idAppUser, PressInfo pressInfo);
		
		Task<int> RemovePressAsync(int idAppUser, int pressId);
		

		Task<IEnumerable<CustomPageInfo>> GetCustomPageAsync(int idAppUser, int? pageId);

		Task<int> SaveCustomPageAsync(int idAppUser, CustomPageInfo customPageInfo);

		Task<int> SaveAllCustomPagesAsync(int idAppUser, List<CustomPageInfo> customPagesInfo);

		Task<int> RemoveCustomPageAsync(int idAppUser, int pageId);


		Task<IEnumerable<VendorPageInfo>> GetVendorPagesAsync(int idAppUser, int? idSource = null);

		Task<IEnumerable<VendorPageSourceInfo>> GetLibrarySourcesAsync(int idAppUser);
	}
}
