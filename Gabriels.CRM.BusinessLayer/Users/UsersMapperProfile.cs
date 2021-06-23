using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Users;
using Gabriels.CRM.DataAccessLayer.Entities.Users;

namespace Gabriels.CRM.BusinessLayer.Views
{
	public class UsersMapperProfile : Profile
	{
		public UsersMapperProfile()
		{
			CreateMap<PaymentInfo, Payment>().ReverseMap();
		}
	}
}
