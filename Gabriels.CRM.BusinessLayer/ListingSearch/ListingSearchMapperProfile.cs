using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.ListingSearch;
using Gabriels.CRM.DataAccessLayer.Entities.ListingSearch;

namespace Gabriels.CRM.BusinessLayer.ListingSearch
{
	public class ListingSearchMapperProfile : Profile
	{
		public ListingSearchMapperProfile()
		{
			CreateMap<ListingSearchTemplateInfo, ListingSearchTemplate>();
		}
	}
}
