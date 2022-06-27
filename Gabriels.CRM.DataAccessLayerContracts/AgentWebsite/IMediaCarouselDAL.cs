using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.AgentWebsite
{
	public interface IMediaCarouselDAL
	{
		Task<IEnumerable<SlideInfo>> GetSlidesAsync(int idAppUser, string type);

		Task<int> SlidesActivationAllSync(int idAppUser, bool activate);

		Task<int> SlidesActivationByIdSync(int idAppUser, bool activate, int id);

		Task<int> SlidesActivationByTabSync(int idAppUser, bool activate,
			bool listings, bool neighborhoods, bool custom);

		Task<object> DisplaySlidesSync(int idAppUser, string activeMedia, string listing, string neighborhood,
			string custom);

		Task<int> DeleteSlideSync(int idAppUser, int idSlide);

		Task<object> GetSlideSettingsSync(int idAppUser, string idListing);

		Task<int> SetSlideSettingsSync(int idAppUser, string idListing, string title, int key);

		Task<int> SetImageSettingsSync(int idAppUser, int? id, string title, string clickThroughLink);

		Task<int> SetVideoSettingsSync(int idAppUser, int? id, string title, string clickThroughLink, string imageUrl,
			string videoUrl);

		Task<int> SaveSlidesAsync(int idAppUser, IEnumerable<SlideInfo> slidesInfo);
	}
}
