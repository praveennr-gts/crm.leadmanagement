using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.ListingNotes;
using Gabriels.CRM.DataAccessLayer.Entities.ListingNotes;

namespace Gabriels.CRM.BusinessLayer.ListingNotes
{
	public class ListingNotesMapperProfile : Profile
	{
		public ListingNotesMapperProfile()
		{
				CreateMap<ListingNoteInfo, ListingNote>();
		}
		
	}
}
