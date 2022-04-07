using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Account.AdminTool;
using Gabriels.CRM.DataAccessLayer.Entities.Account.AdminTool;

namespace Gabriels.CRM.BusinessLayer.Account.AdminTool
{
	public class AdminToolMapperProfile : Profile
	{
		public AdminToolMapperProfile()
		{
			CreateMap<AdminToolTokenInfo, AdminToolToken>();
		}
	}
}
