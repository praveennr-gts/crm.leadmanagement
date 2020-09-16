using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.ListingNotes;

namespace Gabriels.CRM.DataAccessLayerContracts.ListingNotes
{
	[Intercept(InterceptorService.Security)]
	public interface IListingNotesDAL
	{
		Task<int> AddListingNoteAsync(string idListing, string note, string idAgent);
		Task<int> DeleteListingNoteAsync(int idNote, int idAppUserContext, IEnumerable<StringValueInfo> idAgentsShared);
		Task<int> UpdateListingNoteAsync(int idNote, string note, int idAppUserContext, IEnumerable<StringValueInfo> idAgentsShared);
		Task<IEnumerable<ListingNoteInfo>> GetListingNotesAsync(string idListing);
	}
}