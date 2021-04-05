using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.BusinessLayer.Entities.Listings.ListingsES;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing;

namespace Gabriels.CRM.BusinessLayer.Listings
{
	public class ListingsMapperProfile : Profile
	{
		public ListingsMapperProfile()
		{
			CreateMap<AccountSummaryInfo, AccountSummary>()
				.ForMember(dst => dst.NumberOfRentalInquiries, map => map.NullSubstitute(0))
				.ForMember(dst => dst.NumberOfSalesInquiries, map => map.NullSubstitute(0))
				.ForMember(dst => dst.NumberOfSavedRentalSearches, map => map.NullSubstitute(0))
				.ForMember(dst => dst.NumberOfSavedRentalListings, map => map.NullSubstitute(0))
				.ForMember(dst => dst.NumberOfSavedSalesListings, map => map.NullSubstitute(0))
				.ForMember(dst => dst.NumberOfSavedSalesSearches, map => map.NullSubstitute(0))
				.ForMember(dst => dst.MinPriceForSalesSavedListings, map => map.NullSubstitute(0))
				.ForMember(dst => dst.MaxPriceForSalesSavedListings, map => map.NullSubstitute(0))
				.ForMember(dst => dst.MinPriceForRentalSavedListings, map => map.NullSubstitute(0))
				.ForMember(dst => dst.MaxPriceForRentalSavedListings, map => map.NullSubstitute(0));

			CreateMap<MarketPulseDataInfo, MarketPulseData>()
				.ForMember(dst => dst.BuyerNeeds, map => map.NullSubstitute(0))
				.ForMember(dst => dst.PocketListings, map => map.NullSubstitute(0))
				.ForMember(dst => dst.ComingSoon, map => map.NullSubstitute(0))
				.ForMember(dst => dst.ActiveListings, map => map.NullSubstitute(0))
				.ForMember(dst => dst.PendingSales, map => map.NullSubstitute(0))
				.ForMember(dst => dst.ClosedSales, map => map.NullSubstitute(0))
				.ForMember(dst => dst.AverageTimeOnMarket, map => map.NullSubstitute(0))
				.ForMember(dst => dst.AverageSoldPrice, map => map.NullSubstitute(0))
				.ForMember(dst => dst.AveragePricePerSquareFoot, map => map.NullSubstitute(0))
				.ForMember(dst => dst.BrokerListings, map => map.NullSubstitute(0));

			CreateMap<ListingExpenseCategoryInfo, ListingExpenseCategory>();

			CreateMap<CrossMarketingListingInfo, CrossMarketingListing>();

			CreateMap<CrossMarketingListingShareOptionInfo, CrossMarketingListingShareOption>();

			CreateMap<CrossMarketingListingShareUserInfo, CrossMarketingListingShareUser>();

			CreateMap<ListingLeadInfo, ListingLead>()
				.ForMember(dst => dst.Website, map => map.ResolveUsing(src =>
				{
					return new Website(src.IdWebsite, src.WebsiteUrl, src.WebsiteName);
				}));

			CreateMap<ListingDailyQuickLookConfigInfo, ListingDailyQuickLookConfig>();

			CreateMap<ListingAgentInfo, ListingAgent>()
				.ForMember(dst => dst.AgentUrlDomain, map => map.ResolveUsing(src => HelperMethods.SetUrlDomain(src.AgentUrl)))
				.ForMember(dst => dst.AgentOfficeAccountWebsiteUrlDomain, map => map.ResolveUsing(src => HelperMethods.SetUrlDomain(src.AgentOfficeAccountWebsiteUrl)));

			CreateMap<ListingDataInfo, ListingData>();

			CreateMap<ListingExtraDataInfo, ListingExtraData>();

			CreateMap<ListingDataMultimediaInfo, ListingDataMultimedia>();

			CreateMap<TypeMultimediaInfo, TypeMultimedia>();

			CreateMap<ShowingInfo, Showing>();

			CreateMap<InstructionsInfo, Instructions>()
				.ForMember(dst => dst.IfActive, map => map.ResolveUsing(src => src.ActivelyShown == 'N' ? "No" : "Yes"))
				.ForMember(dst => dst.IfVacant, map => map.ResolveUsing(src => src.Vacant == 'N' ? "No" : "Yes"))
				.ForMember(dst => dst.ShowingInstruct, map => map.ResolveUsing(src => src.IdShowingInstructionOption))
				.ForMember(dst => dst.EntryInstruct, map => map.ResolveUsing(src => src.IdEntryInstructionOption))
				.ForMember(dst => dst.InstructDetails, map => map.ResolveUsing(src => src.InstructionDetail))
				.ForMember(dst => dst.Note, map => map.ResolveUsing(src => src.SpecialNotes));

			CreateMap<ListingExpenseInfo, ListingExpense>()
				.ForMember(dst => dst.IdListingExpense, map => map.NullSubstitute(-1))
				.ForMember(dst => dst.Amount, map => map.NullSubstitute(0))
				.ForMember(dst => dst.Date, map => map.MapFrom(src => src.DateCreated));

			CreateMap<MarketingRequestInfo, MarketingRequest>()
				.ForMember(dst => dst.Designer, map => map.MapFrom(src => src.PreferredDesigner));
		}
	}
}
