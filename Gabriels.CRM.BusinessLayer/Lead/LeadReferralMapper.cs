using System;
using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Lead;
using Gabriels.CRM.DataAccessLayer.Entities.Lead;

namespace Gabriels.CRM.BusinessLayer.Lead
{
	public class LeadReferralMapper : Profile
	{
		public LeadReferralMapper()
		{
			CreateMap<LeadReferralSourcesInfo, LeadReferralSources>();
			CreateMap<LeadReferralCategoryInfo, LeadReferralCategory>();
			CreateMap<LeadReferralStatusInfo, LeadReferralStatus>();
			CreateMap<LeadReferralAgentsInfo, LeadReferralAgents>();
			CreateMap<LeadReferralInfo, LeadReferral>().ForMember(dst => dst.IdReferral, map => map.MapFrom(
					src => Convert.ToInt32(src.IdReferral ?? -1)))
				.ForMember(dst => dst.ReferralSource, map => map.MapFrom(
					src => src.ReferralSource ?? ""))
				.ForMember(dst => dst.ReferringAgent, map => map.MapFrom(
					src => src.ReferringAgent ?? ""))
				.ForMember(dst => dst.ReceivingBroker, map => map.MapFrom(
					src => src.ReceivingBroker ?? ""))
				.ForMember(dst => dst.BrokerContact, map => map.MapFrom(
					src => src.BrokerContact ?? ""))
				.ForMember(dst => dst.PhoneNo, map => map.MapFrom(
					src => src.PhoneNo ?? ""))
				.ForMember(dst => dst.ClientPhoneNo, map => map.MapFrom(
					src => src.ClientPhoneNo ?? ""))
				.ForMember(dst => dst.ClientName, map => map.MapFrom(
					src => src.ClientName ?? ""))
				.ForMember(dst => dst.Service, map => map.MapFrom(
					src => src.Service ?? ""))
				.ForMember(dst => dst.Address, map => map.MapFrom(
					src => src.Address ?? ""))
				.ForMember(dst => dst.Category, map => map.MapFrom(
					src => src.Category ?? ""))
				.ForMember(dst => dst.AgentFee, map => map.MapFrom(
					src => Convert.ToDecimal(src.AgentFee.HasValue ? 0 : src.AgentFee)))
				.ForMember(dst => dst.FollowUp, map => map.MapFrom(
					src => src.FollowUp ?? ""))
				.ForMember(dst => dst.ReferralDueOut, map => map.MapFrom(
					src => Convert.ToDecimal(src.ReferralDueOut.HasValue ? 0 : src.ReferralDueOut)))
				.ForMember(dst => dst.Notes, map => map.MapFrom(
					src => src.Notes ?? ""))
				.ForMember(dst => dst.Status, map => map.MapFrom(
					src => src.Status ?? ""))
				.ForMember(dst => dst.ContractPrice, map => map.MapFrom(
					src => Convert.ToDecimal(src.ContractPrice.HasValue ? 0 : src.ContractPrice)))
				.ForMember(dst => dst.SalePrice, map => map.MapFrom(
					src => Convert.ToDecimal(src.SalePrice.HasValue ? 0 : src.SalePrice)))
				.ForMember(dst => dst.ActionCommission, map => map.MapFrom(
					src => Convert.ToDecimal(src.ActionCommission.HasValue ? 0 : src.ActionCommission)))
				.ForMember(dst => dst.ReferralReceived, map => map.MapFrom(
					src => Convert.ToDecimal(src.ReferralReceived.HasValue ? 0 : src.ReferralReceived)))
				.ForMember(dst => dst.ReferralPaidOut, map => map.MapFrom(
					src => Convert.ToDecimal(src.ReferralPaidOut.HasValue ? 0 : src.ReferralPaidOut)))
				.ForMember(dst => dst.Property, map => map.MapFrom(
					src => src.Property ?? ""))
				.ForMember(dst => dst.PaidToCartus, map => map.MapFrom(
					src => Convert.ToDecimal(src.PaidToCartus.HasValue ? 0 : src.PaidToCartus)))
				.ForMember(dst => dst.PaidToAgent, map => map.MapFrom(
					src => Convert.ToDecimal(src.PaidToAgent.HasValue ? 0 : src.PaidToAgent)))
				.ForMember(dst => dst.ReferralType, map => map.MapFrom(
					src => src.ReferralType ?? ""))
				.ForMember(dst => dst.IdLead, map => map.MapFrom(
					src => src.IdLead ?? -1))
				.ForMember(dst => dst.LeadName, map => map.MapFrom(
					src => src.LeadName ?? ""))
				.ForMember(dst => dst.Comments, map => map.MapFrom(
					src => src.Comments ?? ""))
				.ForMember(dst => dst.IdAgent, map => map.MapFrom(
					src => src.IdAgent ?? ""))
				.ForMember(dst => dst.AgentName, map => map.MapFrom(
					src => src.AgentName ?? ""))
				.ForMember(dst => dst.Registered, map => map.MapFrom(
					src => src.Registered ?? ""));
		}
	}
}
