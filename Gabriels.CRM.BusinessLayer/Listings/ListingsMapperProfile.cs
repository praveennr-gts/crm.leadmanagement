using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;


namespace Gabriels.CRM.BusinessLayer.Listings
{
    public class ListingsMapperProfile : Profile
    {
        public ListingsMapperProfile()
        {
            CreateMap<AccountSummaryInfo, BusinessLayer.Entities.Listings.AccountSummary>();
        }
    }
}
