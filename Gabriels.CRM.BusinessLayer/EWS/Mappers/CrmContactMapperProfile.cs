using System;
using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.EWS;
using Gabriels.CRM.DataAccessLayer.Entities.EWS;

namespace Gabriels.CRM.BusinessLayer.EWS.Mappers
{
	public class CrmContactMapperProfile : Profile
	{
		public CrmContactMapperProfile()
		{
			CreateMap<CrmContactInfo, CrmContact>();			
		}
	}
}