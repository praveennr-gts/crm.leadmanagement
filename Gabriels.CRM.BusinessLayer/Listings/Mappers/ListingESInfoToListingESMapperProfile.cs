using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Sales.Elements;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Photo = Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Sales.Elements.Photo;

namespace Gabriels.CRM.BusinessLayer.Listings.Mappers
{
	public class ListingESInfoToListingESMapperProfile : Profile
	{
		public ListingESInfoToListingESMapperProfile()
		{
			CreateMap<ListingESInfo, ListingES>()
				.ForMember(dst => dst.Account, map => map.MapFrom(src =>
					!string.IsNullOrEmpty(src.Account) ? src.Account : string.Empty))
				.ForMember(dst => dst.AccountEmailBCC, map => map.MapFrom(src =>
					src.Meta != null && src.Meta.Leads != null && src.Meta.Leads.Bcc != null &&
					src.Meta.Leads.Bcc.Length > 0
						? string.Join("^", src.Meta.Leads.Bcc)
						: string.Empty))
				.ForMember(dst => dst.AccountEmailLeadType, map => map.MapFrom(src =>
					src.Meta != null && src.Meta.Leads != null && !string.IsNullOrEmpty(src.Meta.Leads.Type)
						? src.Meta.Leads.Type
						: string.Empty))
				.ForMember(dst => dst.AddrCity, map => map.MapFrom(src =>
					src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].City.Value != null
						? src.Addresses[0].City.Value
						: string.Empty))
				.ForMember(dst => dst.AddrCountry, map => map.MapFrom(src =>
					src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].Country.Value != null
						? src.Addresses[0].Country.Value
						: string.Empty))
				.ForMember(dst => dst.AddrCounty, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Addresses != null && src.Addresses.Length > 0)
					{
						return string.Join("^", src.Addresses.Where(a => !string.IsNullOrEmpty(a.County.Value)).Select(ag => ag.County.Value));
					}

					return string.Empty;
				}))
				.ForMember(dst => dst.AddrCountyPrimary, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Addresses != null && src.Addresses.Length > 0)
					{
						var address = src.Addresses.FirstOrDefault(a => a.Primary);
						if (address != null && !string.IsNullOrEmpty(address.County.Value))
						{
							return address.County.Value;
						}
					}

					return string.Empty;
				}))
				.ForMember(dst => dst.AddrCrossStreet, map => map.MapFrom(src =>
					src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].CrossStreet != null
						? src.Addresses[0].CrossStreet
						: string.Empty))
				.ForMember(dst => dst.AddrDisplay, map => map.MapFrom(src =>
					src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].StreetDisplay.Value != null
						? src.Addresses[0].StreetDisplay.Value
						: string.Empty))
				.ForMember(dst => dst.AddrNeighborhood, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Addresses != null && src.Addresses.Length > 0)
					{
						return string.Join("^", src.Addresses.Where(a => !string.IsNullOrEmpty(a.Neighborhood.Value)).Select(ag => ag.Neighborhood.Value));
					}

					return string.Empty;
				}))
				.ForMember(dst => dst.AddrNeighborhoodPrimary, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Addresses != null && src.Addresses.Length > 0)
					{
						var address = src.Addresses.FirstOrDefault(a => a.Primary);
						if (address != null && !string.IsNullOrEmpty(address.Neighborhood.Value))
						{
							return address.Neighborhood.Value;
						}
					}

					return string.Empty;
				}))
				.ForMember(dst => dst.AddrState, map => map.MapFrom(src =>
					src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].State.Value != null
						? src.Addresses[0].State.Value
						: string.Empty))
				.ForMember(dst => dst.AddrStateAbbr, map => map.MapFrom(src =>
					src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].StateAbbreviation != null
						? src.Addresses[0].StateAbbreviation
						: string.Empty))
				.ForMember(dst => dst.AddrZip, map => map.MapFrom(src =>
					src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].Zip != null
						? src.Addresses[0].Zip
						: string.Empty))
				.ForMember(dst => dst.Address, map => map.MapFrom(src =>
					src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].Street != null
						? src.Addresses[0].Street
						: string.Empty))
				.ForMember(dst => dst.AddressDisplay, map => map.MapFrom((src, dest, result) =>
				{
					var address = src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].Street != null
						? src.Addresses[0].Street
						: src.Addresses != null && src.Addresses.Length > 0 &&
						  src.Addresses[0].StreetDisplay.Value != null
							? src.Addresses[0].StreetDisplay.Value
							: string.Empty;
					address = $"{address}{(src.BuildingOrCommunity != null && !string.IsNullOrEmpty(src.BuildingOrCommunity.UnitId) ? ", " + src.BuildingOrCommunity.UnitId : string.Empty)}";
					var parts = new List<string> { address };
					if (src.Addresses != null && src.Addresses.Length > 0)
					{
						parts.AddRange(new List<string>
						{
							src.Addresses[0].City.Value, src.Addresses[0].StateAbbreviation, src.Addresses[0].Zip
						});
					}

					return string.Join(", ", parts.Where(p => !string.IsNullOrWhiteSpace(p)).Distinct().ToArray());
				}))
				.ForMember(dst => dst.AddressFormatted, map => map.MapFrom((src, dest, result) =>
					src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].Street != null
						? src.Addresses[0].Street.Replace("#", string.Empty)
						: src.Addresses != null && src.Addresses.Length > 0 &&
						  src.Addresses[0].StreetDisplay.Value != null
							? src.Addresses[0].StreetDisplay.Value.Replace("#", string.Empty)
							: string.Empty))
				.ForMember(dst => dst.AdvertiserName, map => map.MapFrom(src =>
					src.Advertiser != null && !string.IsNullOrEmpty(src.Advertiser.Name)
						? src.Advertiser.Name
						: string.Empty))
				.ForMember(dst => dst.AdvertiserLogo, map => map.MapFrom(src =>
					src.Advertiser != null && !string.IsNullOrEmpty(src.Advertiser.Logo)
						? src.Advertiser.Logo
						: string.Empty))
				.ForMember(dst => dst.AgentDirectoryAddress1s, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Agents != null && src.Agents.Length > 0)
					{
						var agent = src.Agents.FirstOrDefault(a => a.Address != null && !string.IsNullOrEmpty(a.Address.Street));
						if (agent != null)
						{
							return agent.Address.Street;
						}
					}

					return string.Empty;
				}))
				.ForMember(dst => dst.AgentDirectoryAddress2s, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Agents != null && src.Agents.Length > 0)
					{
						var agent = src.Agents.FirstOrDefault(a => a.Address != null);
						if (agent != null)
						{
							return string.Join(", ", agent.Address.City.Value, agent.Address.State.Value, agent.Address.Zip, agent.Address.Country.Value);
						}
					}

					return string.Empty;
				}))
				.ForMember(dst => dst.AgentDirectoryEmail, map => map.MapFrom(src =>
					src.Agents != null && src.Agents.Length > 0 && src.Agents[0].Contact != null
						? src.Agents[0].Contact.Email
						: string.Empty))
				.ForMember(dst => dst.AgentDirectoryEmails, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Agents != null && src.Agents.Length > 0)
					{
						return string.Join("^", src.Agents.Where(agent => agent.Contact != null && !string.IsNullOrEmpty(agent.Contact.Email)).Select(ag => ag.Contact.Email));
					}

					return null;
				}))
				.ForMember(dst => dst.AgentDirectoryName, map => map.MapFrom(src =>
					src.Agents != null && src.Agents.Length > 0 && src.Agents[0].Name != null
						? src.Agents[0].Name
						: string.Empty))
				.ForMember(dst => dst.AgentDirectoryNames, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Agents != null && src.Agents.Length > 0)
					{
						return string.Join("^", src.Agents.Where(agent => !string.IsNullOrEmpty(agent.Name)).Select(ag => ag.Name));
					}

					return string.Empty;
				}))
				.ForMember(dst => dst.AgentDirectorySubDomains, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Agents != null && src.Agents.Length > 0)
					{
						return string.Join("^", src.Agents.Where(agent => !string.IsNullOrEmpty(agent.Subdomain)).Select(ag => ag.Subdomain));
					}

					return string.Empty;
				}))
				.ForMember(dst => dst.AgentDirectoryTitles, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Agents != null && src.Agents.Length > 0)
					{
						return string.Join("^", src.Agents.Where(agent => !string.IsNullOrEmpty(agent.Title.Value)).Select(ag => ag.Title.Value));
					}

					return string.Empty;
				}))
				.ForMember(dst => dst.AreaDescription, map => map.MapFrom((src, dest, result) =>
					src.Description?.Area?.Description.Value ?? string.Empty))
				.ForMember(dst => dst.BathsFull, map => map.MapFrom((src, dest, result) =>
					src.Features?.Baths != null && src.Features.Baths.Full > -1
						? src.Features.Baths.Full.ToString()
						: string.Empty))
				.ForMember(dst => dst.BathsPartial, map => map.MapFrom((src, dest, result) =>
					src.Features?.Baths != null && src.Features.Baths.Partial > -1
						? src.Features.Baths.Partial.ToString()
						: string.Empty))
				.ForMember(dst => dst.BathsHalf, map => map.MapFrom((src, dest, result) =>
					src.Features?.Baths != null && src.Features.Baths.Half > -1
						? src.Features.Baths.Half.ToString()
						: string.Empty))
				.ForMember(dst => dst.BathsCombined, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Features?.Baths == null || src.Features.Baths.Full < 0 && src.Features.Baths.Half < 0)
					{
						return string.Empty;
					}

					return (src.Features.Baths.Full > -1 ? src.Features.Baths.Full.ToString() : "0") + (src.Features.Baths.Half > 0 ? ".5" : ".0");
				}))
				.ForMember(dst => dst.Bedroom, map => map.MapFrom((src, dest, result) =>
					src.Features?.Bedrooms != null && src.Features.Bedrooms > -1
						? src.Features.Bedrooms.ToString()
						: string.Empty))
				.ForMember(dst => dst.BrokerEmails, map => map.MapFrom(src =>
					src.Broker != null && src.Broker.Contact != null && !string.IsNullOrEmpty(src.Broker.Contact.Email)
						? src.Broker.Contact.Email
						: string.Empty))
				.ForMember(dst => dst.BrokerName, map => map.MapFrom(src =>
					src.Broker != null && !string.IsNullOrEmpty(src.Broker.Name) ? src.Broker.Name : string.Empty))
				.ForMember(dst => dst.BrokerPhonePrimary, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Broker?.Contact?.Phones != null && src.Broker.Contact.Phones.Length > 0)
					{
						var phone = src.Broker.Contact.Phones
							.FirstOrDefault(b => !string.IsNullOrEmpty(b.Number) && b.Type == PhoneType.Primary);
						return phone?.Number;
					}

					return null;
				}))
				.ForMember(dst => dst.BrokerPhoneSecondary, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Broker?.Contact?.Phones != null && src.Broker.Contact.Phones.Length > 0)
					{
						var phone = src.Broker.Contact.Phones.FirstOrDefault(
							b => !string.IsNullOrEmpty(b.Number) && b.Type == PhoneType.Secondary);
						return phone?.Number;
					}

					return null;
				}))
				.ForMember(dst => dst.BuiltYear, map => map.MapFrom(src =>
					src.Features != null ? src.Features.BuiltYear.ToString() : string.Empty))

				// ????
				.ForMember(dst => dst.Category, map => map.MapFrom(src => string.Empty))

				.ForMember(dst => dst.Channel, map => map.MapFrom((src, dest, result) =>
					src.Meta?.Type != null && src.Meta.Type.Length > 0 ? src.Meta.Type[0] : string.Empty))
				.ForMember(dst => dst.CodeMarketStatus, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Meta != null)
					{
						switch (src.Meta.MarketStatus)
						{
							case "Available": return 1;
							case "Contract Pending": return 2;
							case "Sold": return 4;
							case "Back on Market": return 8;
							case "Under Contract": return 16;
							case "Rented": return 32;
						}
					}

					return 0;
				}))
				.ForMember(dst => dst.CommentsAlternative, map => map.MapFrom(src =>
					src.Description != null && src.Description.Details != null &&
					src.Description.Details.Alternative.Value != null
						? src.Description.Details.Alternative.Value
						: string.Empty))

				// ????
				.ForMember(dst => dst.CommentsAlternativeShort, map => map.MapFrom(src => string.Empty))

				.ForMember(dst => dst.CommentsLong, map => map.MapFrom(src =>
					src.Description != null && src.Description.Details != null &&
					src.Description.Details.Full.Value != null
						? src.Description.Details.Full.Value
						: string.Empty))
				.ForMember(dst => dst.CommentsShort, map => map.MapFrom(src =>
					src.Description != null && src.Description.Details != null &&
					src.Description.Details.Excerpt.Value != null
						? src.Description.Details.Excerpt.Value
						: string.Empty))

				.ForMember(dst => dst.ContactEmails, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Agents != null && src.Agents.Length > 0)
					{
						return string.Join("^", src.Agents.Where(agent => agent.Contact != null && !string.IsNullOrEmpty(agent.Contact.Email)).Select(ag => ag.Contact.Email));
					}

					return null;
				}))
				.ForMember(dst => dst.ContactNames, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Agents != null && src.Agents.Length > 0)
					{
						return string.Join("^", src.Agents.Where(agent => !string.IsNullOrEmpty(agent.Name)).Select(ag => ag.Name));
					}

					return null;
				}))
				.ForMember(dst => dst.ContactPhonePrimaries, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Agents != null && src.Agents.Length > 0)
					{
						var phones = src.Agents.Where(a => a.Contact?.Phones != null && a.Contact.Phones.Length > 0)
							.Select(ag => ag.Contact.Phones.FirstOrDefault(pp => pp.Type.Equals(PhoneType.Primary)));
						return string.Join("^", phones.Where(phone => phone != null && !string.IsNullOrEmpty(phone.Number)).Select(p => HelperMethods.UsPhoneFormat(p.Number)));
					}

					return null;
				}))
				.ForMember(dst => dst.ContactPhoneSecondaries, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Agents != null && src.Agents.Length > 0)
					{
						var phones = src.Agents.Where(a => a.Contact?.Phones != null && a.Contact.Phones.Length > 0)
							.Select(ag => ag.Contact.Phones.FirstOrDefault(pp => pp.Type.Equals(PhoneType.Secondary)));
						return string.Join("^", phones.Where(phone => phone != null && !string.IsNullOrEmpty(phone.Number)).Select(p => HelperMethods.UsPhoneFormat(p.Number)));
					}

					return null;
				}))
				.ForMember(dst => dst.ContactPhotos, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Agents != null && src.Agents.Length > 0)
					{
						return string.Join("^", src.Agents.Where(agent => !string.IsNullOrEmpty(agent.Photo)).Select(ag => ag.Photo));
					}

					return null;
				}))
				.ForMember(dst => dst.DateAdded, map => map.MapFrom(src =>
					src.Meta != null && src.Meta.Date != null && src.Meta.Date.Added != null
						? src.Meta.Date.Added
						: DateTime.MinValue))
				.ForMember(dst => dst.DateLastUpdated, map => map.MapFrom(src =>
					src.Meta != null && src.Meta.Date != null && src.Meta.Date.LastUpdated != null
						? src.Meta.Date.LastUpdated
						: DateTime.MinValue))
				.ForMember(dst => dst.DaysOnMarket, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Meta?.Date?.Added != null)
					{
						var today = DateTime.Today;
						if (src.Meta.Date.Added <= today)
						{
							return ((TimeSpan)(today - src.Meta.Date.Added)).Days + 1;
						}
					}

					return 0;
				}))
				.ForMember(dst => dst.DecodeConstructionType, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Features?.ConstructionTypes != null && src.Features.ConstructionTypes.Length > 0)
					{
						return string.Join("^", src.Features.ConstructionTypes);
					}

					return null;
				}))
				.ForMember(dst => dst.DecodeCoolingType, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Features?.CoolingTypes != null && src.Features.CoolingTypes.Length > 0)
					{
						return string.Join("^", src.Features.CoolingTypes);
					}

					return null;
				}))
				.ForMember(dst => dst.DecodeListingDescriptionType, map => map.MapFrom(src =>
					src.Features != null && src.Features.DescriptionTypes != null &&
					src.Features.DescriptionTypes.Length > 0
						? src.Features.DescriptionTypes[0]
						: null))
				.ForMember(dst => dst.DecodeMarketStatus, map => map.MapFrom(src =>
					src.Meta != null && src.Meta.MarketStatus != null ? src.Meta.MarketStatus : null))
				.ForMember(dst => dst.DecodeOptions, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Features?.Options != null && src.Features.Options.Length > 0)
					{
						return string.Join("^", src.Features.Options);
					}

					return null;
				}))
				.ForMember(dst => dst.DecodeParking, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Features?.ParkingTypes != null && src.Features.ParkingTypes.Length > 0)
					{
						return string.Join("^", src.Features.ParkingTypes);
					}

					return null;
				}))
				.ForMember(dst => dst.DecodePopularFeature, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Features?.PopularFeatures != null && src.Features.PopularFeatures.Length > 0)
					{
						return string.Join("^", src.Features.PopularFeatures);
					}

					return null;
				}))
				.ForMember(dst => dst.DecodePropertyType, map => map.MapFrom(src =>
					src.Features != null && src.Features.PropertyType != null
						? src.Features.PropertyType
						: string.Empty))

				// ????
				.ForMember(dst => dst.DripMarketingCampaigns, map => map.MapFrom(src => new string[] { }))
				// ????
				.ForMember(dst => dst.ExpirationDate, map => map.MapFrom(src => string.Empty))

				.ForMember(dst => dst.Expired, map => map.MapFrom((src, dest, result) =>
				{
					DateTime sevenDaysAgo = DateTime.Now.AddDays(-7);
					if (src.Meta?.Date?.LastUpdated != null)
					{
						return src.Meta.Date.LastUpdated <= sevenDaysAgo;
					}

					return false;
				}))
				.ForMember(dst => dst.Floorplans, map => map.MapFrom((src, dest, result) =>
				{
					var floorPlans = new List<KeyValuePair<int, string>>();
					if (src.Media?.Floorplans != null && src.Media.Floorplans.Length > 0)
					{
						floorPlans.AddRange(src.Media.Floorplans.Where(f => !string.IsNullOrEmpty(f.Url))
							.Select((t, j) => new KeyValuePair<int, string>(j + 1, t.Url)));
					}

					return floorPlans;
				}))
				.ForMember(dst => dst.GeoLatLng, map => map.MapFrom(src =>
					src.Location != null && src.Location.Length > 0
						? $"{src.Location[1]},{src.Location[0]}"
						: string.Empty))
				.ForMember(dst => dst.IdActiveListing,
					map => map.MapFrom(src => !string.IsNullOrEmpty(src.Id) ? src.Id : string.Empty))
				.ForMember(dst => dst.IdAgents, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Agents != null && src.Agents.Length > 0)
					{
						return string.Join("^", src.Agents.Where(agent => !string.IsNullOrEmpty(agent.Id)).Select(ag => ag.Id));
					}

					return string.Empty;
				}))
				.ForMember(dst => dst.IdAgentsShared, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Meta?.IdAgentsShared != null && src.Meta.IdAgentsShared.Length > 0)
					{
						return string.Join("^", src.Meta.IdAgentsShared);
					}

					return string.Empty;
				}))
				.ForMember(dst => dst.IdBroker, map => map.MapFrom(src =>
					src.Broker != null && src.Broker.Id != null ? src.Broker.Id : string.Empty))
				.ForMember(dst => dst.IdClient, map => map.MapFrom(src => src.IdClient))
				.ForMember(dst => dst.IdListing, map => map.MapFrom(src =>
					!string.IsNullOrEmpty(src.Id) ? src.Id : string.Empty))
				.ForMember(dst => dst.IdMLS, map => map.MapFrom(src =>
					src.Meta != null && src.Meta.IdMLS != null && src.Meta.IdMLS.Length > 0
						? src.Meta.IdMLS[0]
						: string.Empty))
				.ForMember(dst => dst.IdWeb, map => map.MapFrom(src =>
					src.Meta != null && src.Meta.IdWeb != null ? src.Meta.IdWeb : string.Empty))
				.ForMember(dst => dst.Inclusions, map => map.MapFrom(src =>
					src.Features != null && src.Features.PopularFeatures != null &&
					src.Features.PopularFeatures.Length > 0
						? string.Join(",", src.Features.PopularFeatures)
						: string.Empty))
				.ForMember(dst => dst.IsBrokerListing, map => map.MapFrom(src =>
					src.Meta != null && src.Meta.DataSourceType != null &&
					src.Meta.DataSourceType == "Broker Listings"))
				.ForMember(dst => dst.LotAcreage, map => map.MapFrom(src =>
					src.Size != null && src.Size.Lot != null && src.Size.Lot.Imperial != null &&
					src.Size.Lot.Imperial.Value != null
						? src.Size.Lot.Imperial.Value
						: string.Empty))
				.ForMember(dst => dst.LotSizeDisplay, map => map.MapFrom(src =>
					src.Size != null && src.Size.Lot != null && src.Size.Lot.Imperial != null &&
					src.Size.Lot.Imperial.Display != null
						? src.Size.Lot.Imperial.Display
						: string.Empty))
				.ForMember(dst => dst.MonthlyCCMaintenance, map => map.MapFrom(src =>
					src.Price != null && src.Price.Maintenance != null && src.Price.Maintenance.Monthly != null &&
					src.Price.Maintenance.Monthly.Value != null
						? src.Price.Maintenance.Monthly.Value
						: string.Empty))
				.ForMember(dst => dst.MonthlyCCMaintenanceUnformatted, map => map.MapFrom(src =>
					src.Price != null && src.Price.Maintenance != null && src.Price.Maintenance.Monthly != null &&
					src.Price.Maintenance.Monthly.Value != null
						? Convert.ToDouble(src.Price.Maintenance.Monthly.Value)
						: 0))
				.ForMember(dst => dst.NameCountryISO3, map => map.MapFrom(src =>
					src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].CountryISO3 != null
						? src.Addresses[0].CountryISO3
						: string.Empty))
				.ForMember(dst => dst.Neighborhood, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Addresses != null && src.Addresses.Length > 0)
					{
						return string.Join(",", src.Addresses.Where(adr => !string.IsNullOrEmpty(adr.Neighborhood.Value)).Select(n => n.Neighborhood.Value));
					}

					return string.Empty;
				}))
				.ForMember(dst => dst.OpenHouse, map => map.MapFrom(src => new string[] { }))
				.ForMember(dst => dst.OpenHouseDate, map => map.MapFrom(src => string.Empty))
				.ForMember(dst => dst.OpenHouseDate2, map => map.MapFrom(src => string.Empty))
				.ForMember(dst => dst.OpenHouseDate3, map => map.MapFrom(src => string.Empty))
				.ForMember(dst => dst.OpenHouseDate4, map => map.MapFrom(src => string.Empty))
				.ForMember(dst => dst.OpenHouseTime, map => map.MapFrom(src => string.Empty))
				.ForMember(dst => dst.OpenHouseTime2, map => map.MapFrom(src => string.Empty))
				.ForMember(dst => dst.OpenHouseTime3, map => map.MapFrom(src => string.Empty))
				.ForMember(dst => dst.OpenHouseTime4, map => map.MapFrom(src => string.Empty))
                .ForMember(dst => dst.OpenHousesFrom, map => map.MapFrom((src, dest, result) =>
                {
                    // Cache open houses per listing (key = ListingId, TTL = last OpenHouse.To + 1 hour,
                    // refreshed on every call). If ES has no open house data for this listing, fall back
                    // to whatever is currently cached.
                    var openHouses = OpenHouseCacheProvider.GetOpenHouses(src.Id, src.OpenHouses);
                    if (openHouses != null && openHouses.Length > 0)
                    {
                        return openHouses.Where(oh => oh.From != null).Select(o => o.From.DateTime); // TODO filter here is potentially mangling data
                    }

                    return null;
                }))
                .ForMember(dst => dst.OpenHousesTo, map => map.MapFrom((src, dest, result) =>
                {
                    // See OpenHousesFrom above - same ES-first, cache-fallback resolution.
                    var openHouses = OpenHouseCacheProvider.GetOpenHouses(src.Id, src.OpenHouses);
                    if (openHouses != null && openHouses.Length > 0)
                    {
                        return openHouses.Where(oh => oh.To != null).Select(o => o.To.DateTime); // TODO filter here is potentially mangling data
                    }

                    return null;
                }))
                .ForMember(dst => dst.OpenHouseCustom, map => map.MapFrom((src, dest, result) =>
				{
					if (src.OpenHouses != null && src.OpenHouses.Length > 0)
					{
						return src.OpenHouses.Select(o => string.IsNullOrEmpty(o.Custom) ? string.Empty : o.Custom);
					}

					return null;
				}))
				.ForMember(dst => dst.Photos, map => map.MapFrom((src, dest, result) =>
				{
					var photos = new List<KeyValuePair<int, string>>();
					if (src.Media?.Photos != null && src.Media.Photos.Length > 0)
					{
						photos.AddRange(src.Media.Photos.Where(p => !string.IsNullOrEmpty(p.Url))
							.Select((t, j) => new KeyValuePair<int, string>(j + 1, t.Url)));
					}

					return photos;
				}))
				.ForMember(dst => dst.PhotosUrlEncoded, map => map.MapFrom((src, dest, result) =>
				{
					var photos = new List<KeyValuePair<int, string>>();
					if (src.Media?.Photos != null && src.Media.Photos.Length > 0)
					{
						photos.AddRange(src.Media.Photos.Where(p => !string.IsNullOrEmpty(p.Url)).Select((t, j) =>
							new KeyValuePair<int, string>(j + 1, HttpUtility.UrlEncode(t.Url))));
					}

					return photos;
				}))
				.ForMember(dst => dst.PostedDaysAgo, map => map.MapFrom((src, dest, result) =>
				{
					var daysOnMarket = -1;
					if (src.Meta?.Date?.Added != null)
					{
						var today = DateTime.Today;
						if (src.Meta.Date.Added <= today)
						{
							daysOnMarket = ((TimeSpan)(today - src.Meta.Date.Added)).Days + 1;
						}
					}

					switch (daysOnMarket)
					{
						case -1: return string.Empty;
						case 0: return "Today";
						case 1: return "Yesterday";
						default: return $"{daysOnMarket} days ago";
					}
				}))
				.ForMember(dst => dst.Price, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Price != null && !string.IsNullOrEmpty(src.Price.Display))
					{
						return src.Price.Display;
					}

					return string.Empty;
				}))
				.ForMember(dst => dst.PriceDisplay, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Price != null && !string.IsNullOrEmpty(src.Price.Display))
					{
						return src.Price.Display;
					}

					return string.Empty;
				}))
				.ForMember(dst => dst.PriceLocal, map => map.MapFrom((src, dest, result) =>
				{
					double price = 0;
					return src.Price == null
						? 0
						: double.TryParse(src.Price.Local, out price)
							? price
							: (string.IsNullOrEmpty(src.Price.LocalCurrency) || src.Price.LocalCurrency.ToUpper() == "USD") && double.TryParse(src.Price.Value, out price)
								? price
								: 0;
				}))
				.ForMember(dst => dst.PriceLocalCurrency, map => map.MapFrom((src, dest, result) =>
					{
						if (src.Price != null && !string.IsNullOrEmpty(src.Price.LocalCurrency))
						{
							return src.Price.LocalCurrency;
						}

						return "USD";
					}))
				.ForMember(dst => dst.PriceUnformatted, map => map.MapFrom((src, dest, result) =>
				{
					double price = 0;
					if (src.Price != null && !string.IsNullOrEmpty(src.Price.Value) && double.TryParse(src.Price.Value, out price))
					{
						return price;
					}

					return 0;
				}))
				.ForMember(dst => dst.PrimaryContactEmail, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Agents != null && src.Agents.Length > 0)
					{
						foreach (var agent in src.Agents)
						{
							if (agent.Contact != null && !string.IsNullOrEmpty(agent.Contact.Email))
							{
								return agent.Contact.Email;
							}
						}
					}

					return null;
				}))
				.ForMember(dst => dst.PrimaryContactName, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Agents != null && src.Agents.Length > 0)
					{
						var salesAgents = src.Agents.Where(a => !string.IsNullOrEmpty(a.Name)).ToList();
						if (salesAgents.Any())
						{
							return salesAgents.FirstOrDefault()?.Name;
						}
					}

					return null;
				}))
				.ForMember(dst => dst.PrimaryContactPhone, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Agents != null && src.Agents.Length > 0)
					{
						foreach (var agent in src.Agents)
						{
							if (agent.Contact?.Phones != null && agent.Contact.Phones.Length > 0)
							{
								var agentWithPhone = agent.Contact.Phones.Where(p =>
									p.Type == PhoneType.Primary && !string.IsNullOrEmpty(p.Number)).ToList();
								if (agentWithPhone.Any())
								{
									return agentWithPhone.FirstOrDefault()?.Number;
								}
							}
						}
					}

					return null;
				}))
				.ForMember(dst => dst.PrimaryContactPhoto, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Agents != null && src.Agents.Length > 0)
					{
						var agent = src.Agents.Where(a => !string.IsNullOrEmpty(a.Photo)).ToList();
						if (agent.Any())
						{
							return agent.FirstOrDefault()?.Photo;
						}
					}

					return null;
				}))
				.ForMember(dst => dst.PropertyThumbnail, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Media != null && !string.IsNullOrEmpty(src.Media.Thumbnail))
					{
						return src.Media.Thumbnail;
					}

					return string.Empty;
				}))
				.ForMember(dst => dst.PropertyThumbnailEncoded, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Media != null && !string.IsNullOrEmpty(src.Media.Thumbnail))
					{
						return HttpUtility.UrlEncode(src.Media.Thumbnail);
					}

					return string.Empty;
				}))
				.ForMember(dst => dst.PropertyWebsiteURL, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Meta != null && !string.IsNullOrEmpty(src.Meta.Website))
					{
						return src.Meta.Website;
					}

					return string.Empty;
				}))
				.ForMember(dst => dst.RealEstateTaxAnnual, map => map.MapFrom((src, dest, result) =>
				{
					double annualTax = 0;
					if (src.Price?.Tax?.Annual != null &&
						!string.IsNullOrEmpty(src.Price.Tax.Annual.Value) &&
						double.TryParse(src.Price.Tax.Annual.Value, out annualTax))
					{
						return $"{annualTax:C}";
					}

					return string.Empty;
				}))
				.ForMember(dst => dst.RealEstateTaxAnnualLocal, map => map.MapFrom((src, dest, result) =>
				{
					double annualTax = 0;
					if (src.Price?.Tax?.Annual != null &&
						!string.IsNullOrEmpty(src.Price.Tax.Annual.Local) &&
						double.TryParse(src.Price.Tax.Annual.Local, out annualTax))
					{
						return $"{annualTax:C}";
					}

					return string.Empty;
				}))
				.ForMember(dst => dst.RealEstateTaxAnnualUnformatted, map => map.MapFrom((src, dest, result) =>
				{
					double annualTax = 0;
					if (src.Price?.Tax?.Annual != null &&
						!string.IsNullOrEmpty(src.Price.Tax.Annual.Value) &&
						double.TryParse(src.Price.Tax.Annual.Value, out annualTax))
					{
						return annualTax;
					}

					return 0;
				}))
				.ForMember(dst => dst.RealEstateTaxMonthly, map => map.MapFrom((src, dest, result) =>
				{
					double tax = 0;
					if (src.Price?.Tax?.Monthly != null &&
						!string.IsNullOrEmpty(src.Price.Tax.Monthly.Value) &&
						double.TryParse(src.Price.Tax.Monthly.Value, out tax))
					{
						return $"{tax:C}";
					}

					return string.Empty;
				}))
				.ForMember(dst => dst.RealEstateTaxMonthlyLocal, map => map.MapFrom((src, dest, result) =>
				{
					double tax = 0;
					if (src.Price?.Tax?.Monthly != null &&
						!string.IsNullOrEmpty(src.Price.Tax.Monthly.Local) &&
						double.TryParse(src.Price.Tax.Monthly.Local, out tax))
					{
						return $"{tax:C}";
					}

					return string.Empty;
				}))
				.ForMember(dst => dst.RealEstateTaxMonthlyUnformatted, map => map.MapFrom((src, dest, result) =>
				{
					double tax = 0;
					if (src.Price?.Tax?.Monthly != null &&
						!string.IsNullOrEmpty(src.Price.Tax.Monthly.Value) &&
						double.TryParse(src.Price.Tax.Monthly.Value, out tax))
					{
						return tax;
					}

					return 0;
				}))
				.ForMember(dst => dst.RecordType, map => map.MapFrom((src, dest, result) =>
					src.Meta?.Type != null && src.Meta.Type.Contains("Sold") ? "R" : "L"))
				.ForMember(dst => dst.SeoURL,
					map => map.MapFrom(src =>
						src.Meta != null && !string.IsNullOrEmpty(src.Meta.Website) ? src.Meta.Website : string.Empty))
				.ForMember(dst => dst.SqFeetInteriorDisplay, map => map.MapFrom(src =>
					src.Size != null && src.Size.Interior != null && src.Size.Interior.Imperial != null &&
					src.Size.Interior.Imperial.Display != null
						? src.Size.Interior.Imperial.Display
						: src.Size != null && src.Size.Interior != null && src.Size.Interior.Imperial != null &&
						  src.Size.Interior.Imperial.Value != null
							? src.Size.Interior.Imperial.Value
							: string.Empty))
				.ForMember(dst => dst.SqMeterInteriorDisplay, map => map.MapFrom(src =>
					src.Size != null && src.Size.Interior != null && src.Size.Interior.Metric != null &&
					src.Size.Interior.Metric.Display != null
						? src.Size.Interior.Metric.Display
						: string.Empty))
				.ForMember(dst => dst.SqFootAveragePrice, map => map.MapFrom(src =>
					src.Price != null && src.Price.SqFootAverageValue != null
						? src.Price.SqFootAverageValue
						: string.Empty))
				.ForMember(dst => dst.Subdivision, map => map.MapFrom(src =>
					src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].Subdivision.Value != null
						? src.Addresses[0].Subdivision.Value
						: string.Empty))
				.ForMember(dst => dst.UnitAptId, map => map.MapFrom(src =>
					src.BuildingOrCommunity != null && !string.IsNullOrEmpty(src.BuildingOrCommunity.UnitId)
						? src.BuildingOrCommunity.UnitId
						: string.Empty))
				.ForMember(dst => dst.BuildingName, map => map.MapFrom(src =>
					src.BuildingOrCommunity != null && !string.IsNullOrEmpty(src.BuildingOrCommunity.Name.Value)
						? src.BuildingOrCommunity.Name.Value
						: string.Empty))
				.ForMember(dst => dst.VideoEmbedCode, map => map.MapFrom(src =>
					src.Media != null && !string.IsNullOrEmpty(src.Media.VideoEmbedCode)
						? src.Media.VideoEmbedCode
						: string.Empty))
				.ForMember(dst => dst.VideoTour, map => map.MapFrom(src =>
					src.Media != null && !string.IsNullOrEmpty(src.Media.VideoTour)
						? src.Media.VideoTour
						: string.Empty))
				.ForMember(dst => dst.VirtualTour, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Media != null)
					{
						if (!string.IsNullOrEmpty(src.Media.VirtualTour))
						{
							return src.Media.VirtualTour;
						}
					}

					return string.Empty;
				}))
				.ForMember(dst => dst.VirtualTour3D, map => map.MapFrom((src, dest, result) =>
				{
					if (src.Media != null)
					{
						if (!string.IsNullOrEmpty(src.Media.VirtualTour3D))
						{
							return src.Media.VirtualTour3D;
						}
					}

					return string.Empty;
				}))
				.ForMember(dst => dst.StatusFlags, map => map.MapFrom(src => src.Flags.Status))
				.ForMember(dst => dst.IsManuallyEntered, map => map.MapFrom(src => src.Meta.IdWeb != null &&
					src.Meta.IdWeb.StartsWith("crm", StringComparison.OrdinalIgnoreCase) &&
					src.Meta.IdWeb.EndsWith("el", StringComparison.OrdinalIgnoreCase)))
                .ForMember(dst => dst.PhotosWithCaption, map => map.MapFrom(src => src.Media.Photos));

            CreateMap<Photo, Entities.Listings.ListingsES.Listing.Photo>()
                .ForMember(dst => dst.Caption, map => map.MapFrom(src => src.Caption.Value));
        }
	}
}
