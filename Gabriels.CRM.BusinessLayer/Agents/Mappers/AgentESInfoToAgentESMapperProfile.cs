using System;
using AutoMapper;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Agent;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Sales.Elements;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Entities.Agents;

namespace Gabriels.CRM.BusinessLayer.Agents.Mappers
{
	public class AgentESInfoToAgentESMapperProfile : Profile
	{
		public AgentESInfoToAgentESMapperProfile()
		{
			CreateMap<AgentESInfo, AgentES>()
				.ForMember(dst => dst.Account, map => map.MapFrom((src, dest, result) => !string.IsNullOrEmpty(src.Account) ? src.Account : string.Empty))
				.ForMember(dst => dst.AddrCity,
					map => map.MapFrom((src, dest, result) =>
						src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].City.Value != null
							? src.Addresses[0].City.Value
							: string.Empty))
				.ForMember(dst => dst.AddrCountry,
					map => map.MapFrom((src, dest, result) =>
						src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].Country.Value != null
							? src.Addresses[0].Country.Value
							: string.Empty))
				.ForMember(dst => dst.AddrState,
					map => map.MapFrom((src, dest, result) =>
						src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].State.Value != null
							? src.Addresses[0].State.Value
							: string.Empty))
				.ForMember(dst => dst.AddrZip,
					map => map.MapFrom((src, dest, result) =>
						src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].Zip != null
							? src.Addresses[0].Zip
							: string.Empty))
				.ForMember(dst => dst.Agent1Address1,
					map => map.MapFrom((src, dest, result) =>
						src.Addresses != null && src.Addresses.Length > 0 &&
						src.Addresses[0].StreetDisplay.Value != null
							? src.Addresses[0].StreetDisplay.Value
							: string.Empty))
				.ForMember(dst => dst.Agent1Name,
					map => map.MapFrom((src, dest, result) =>
						src.Meta != null && !string.IsNullOrEmpty(src.Meta.Name) ? src.Meta.Name : string.Empty))
				.ForMember(dst => dst.AgentDesignation,
					map => map.MapFrom((src, dest, result) =>
						src.Features != null && src.Features.Designations != null
							? string.Join("^", src.Features.Designations.Where(d => !string.IsNullOrEmpty(d)))
							: string.Empty))
				.ForMember(dst => dst.Agent1NameLast,
					map => map.MapFrom((src, dest, result) =>
						src.Meta != null && !string.IsNullOrEmpty(src.Meta.LastName) ? src.Meta.LastName : string.Empty))
				.ForMember(dst => dst.AgentPhoneMobile,
					map => map.MapFrom((src, dest, result) =>
					{
						if (src.Meta != null && src.Meta.Contact != null && src.Meta.Contact.Phones != null &&
							src.Meta.Contact.Phones.Any(p => p.Type == PhoneType.Mobile))
						{
							return src.Meta.Contact.Phones.First(p => p.Type == PhoneType.Mobile).Number;
						}

						return string.Empty;
					}))
				.ForMember(dst => dst.AgentPhoneOffice,
					map => map.MapFrom((src, dest, result) =>
					{
						if (src.Meta != null && src.Meta.Contact != null && src.Meta.Contact.Phones != null &&
							src.Meta.Contact.Phones.Any(p => p.Type == PhoneType.Office))
						{
							return src.Meta.Contact.Phones.First(p => p.Type == PhoneType.Office).Number;
						}

						return string.Empty;
					}))
				.ForMember(dst => dst.AgentPhonePrimary,
					map => map.MapFrom((src, dest, result) =>
					{
						if (src.Meta != null && src.Meta.Contact != null && src.Meta.Contact.Phones != null &&
							src.Meta.Contact.Phones.Any(p => p.Type == PhoneType.Primary))
						{
							return src.Meta.Contact.Phones.First(p => p.Type == PhoneType.Primary).Number;
						}

						return string.Empty;
					}))
				.ForMember(dst => dst.AgentTitle,
					map => map.MapFrom((src, dest, result) =>
						src.Description != null && src.Description.Title != null && src.Description.Title.Any()
							? src.Description.Title[0]
							: string.Empty))
				.ForMember(dst => dst.FacebookUrl,
					map => map.MapFrom((src, dest, result) =>
					{
						if (src.Meta != null && src.Meta.SocialMedia != null && src.Meta.SocialMedia.Items != null && src.Meta.SocialMedia.Items.Any())
						{
							var item = src.Meta.SocialMedia.Items.First(sm => sm.Name.Equals("facebook", StringComparison.InvariantCultureIgnoreCase));
							if (item != null)
								return item.Url;
						}

						return string.Empty;
					}))
				.ForMember(dst => dst.IdAgent, map => map.MapFrom((src, dest, result) => !string.IsNullOrEmpty(src.Id) ? src.Id : string.Empty))
				.ForMember(dst => dst.InstagramUrl,
					map => map.MapFrom((src, dest, result) =>
					{
						if (src.Meta != null && src.Meta.SocialMedia != null && src.Meta.SocialMedia.Items != null && src.Meta.SocialMedia.Items.Any())
						{
							var item = src.Meta.SocialMedia.Items.First(sm => sm.Name.Equals("instagram", StringComparison.InvariantCultureIgnoreCase));
							if (item != null)
								return item.Url;
						}

						return string.Empty;
					}))
				.ForMember(dst => dst.LinkedInUrl,
					map => map.MapFrom((src, dest, result) =>
					{
						if (src.Meta != null && src.Meta.SocialMedia != null && src.Meta.SocialMedia.Items != null && src.Meta.SocialMedia.Items.Any())
						{
							var item = src.Meta.SocialMedia.Items.First(sm => sm.Name.Equals("linkedin", StringComparison.InvariantCultureIgnoreCase));
							if (item != null)
								return item.Url;
						}

						return string.Empty;
					}))
				.ForMember(dst => dst.PrimaryAgentProfile,
					map => map.MapFrom((src, dest, result) =>
						src.Description != null && src.Description.Details != null &&
						!string.IsNullOrEmpty(src.Description.Details.Full.Value)
							? src.Description.Details.Full.Value
							: string.Empty))
				.ForMember(dst => dst.PrimaryContactEmail,
					map => map.MapFrom((src, dest, result) =>
						src.Meta != null && src.Meta.Contact != null && !string.IsNullOrEmpty(src.Meta.Contact.Email)
							? src.Meta.Contact.Email
							: string.Empty))
				.ForMember(dst => dst.PrimaryContactPhoto,
					map => map.MapFrom((src, dest, result) =>
						src.Media != null && !string.IsNullOrEmpty(src.Media.Photo) ? src.Media.Photo : string.Empty))
				.ForMember(dst => dst.TwitterUrl,
					map => map.MapFrom((src, dest, result) =>
					{
						if (src.Meta != null && src.Meta.SocialMedia != null && src.Meta.SocialMedia.Items != null && src.Meta.SocialMedia.Items.Any())
						{
							var item = src.Meta.SocialMedia.Items.First(sm => sm.Name.Equals("twitter", StringComparison.InvariantCultureIgnoreCase));
							if (item != null)
								return item.Url;
						}

						return string.Empty;
					}));
		}
	}
}
