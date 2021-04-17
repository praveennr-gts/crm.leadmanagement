using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using FluentValidation.Internal;
using Gabriels.CRM.BusinessLayer.Entities.Billings;
using Gabriels.CRM.BusinessLayer.Entities.Lead;
using Gabriels.CRM.DataAccessLayer.Entities.Lead;

namespace Gabriels.CRM.BusinessLayer.Lead
{
	public class LeadRoutingMapper : Profile
	{
		public LeadRoutingMapper()
		{
			CreateMap<LeadRoutingInfo, LeadRouting>()
				.ForMember(dst => dst.RoutingAgentList,
					map => map.MapFrom((src, dest, result) =>
					{
						var output = new List<string>();
						if (!string.IsNullOrEmpty(src.RoutingAgentList))
						{
							output = src.RoutingAgentList.Split(',').ToList();
						}

						return output;
					}))
				.ForMember(dst => dst.Active,
					map => map.MapFrom((src, dest, result) =>
						string.Equals(src.Active, "Y", StringComparison.InvariantCultureIgnoreCase)));

			CreateMap<LeadRoutingTypeInfo, LeadRoutingType>();
			CreateMap<FloorDutyInfo, FloorDuty>();
			CreateMap<AgentRankInfo, AgentRank>();
		}
	}
}
