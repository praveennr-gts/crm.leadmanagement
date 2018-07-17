using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.QuickSearch;
using Gabriels.CRM.DataAccessLayer.Entities.QuickSearch;

namespace Gabriels.CRM.BusinessLayer.QuickSearch
{
	public class QuickSearchMapperProfile : Profile
	{
		public QuickSearchMapperProfile()
		{
			CreateMap<QuickSearchResultItemInfo, QuickSearchResultItem>();
		}
	}
}
