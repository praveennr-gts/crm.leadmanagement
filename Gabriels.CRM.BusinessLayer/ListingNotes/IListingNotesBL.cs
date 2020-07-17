using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.ListingNotes;

namespace Gabriels.CRM.BusinessLayer.ListingNotes
{
	public interface IListingNotesBL
	{
		Task<bool> AddListingNoteAsync(string note, string idListing);
		Task<bool> DeleteListingNoteAsync(int idNote, string idListing);
		Task<bool> UpdateListingNoteAsync(int idNote, string note, string idListing);
		Task<IEnumerable<ListingNote>> GetListingNotesAsync(string idListing);
	}
}
