using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.MassEmail;
using Gabriels.CRM.DataAccessLayer.Entities.MassEmail;

namespace Gabriels.CRM.BusinessLayer.MassEmail
{
	public class MassEmailMapperProfile:Profile
	{
		public MassEmailMapperProfile()
		{
			CreateMap<MassEmailStatsInfo, MassEmailStats>();

			CreateMap<MassEmailClickThroughUrlStatsInfo, MassEmailClickThroughUrlStats>();

			CreateMap<MassEmailContactStatsInfo, MassEmailContactStats>()
			.ForMember(dst => dst.ClickThroughUrlStats, 
				map => map.MapFrom((src, dest, result) => src.ClickThroughUrl != null ? src.ClickThroughUrl.GroupBy(url => url)
					.Select(group  => new KeyValuePair<string,int>(@group.Key, @group.Count())) : new List<KeyValuePair<string, int>> ()));
		}
	}
}
