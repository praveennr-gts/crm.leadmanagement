using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Common;

namespace Gabriels.CRM.BusinessLayer
{
    public class CommonMapperProfile : Profile
    {
		public CommonMapperProfile()
        {
			CreateMap<IntValueInfo, IntValue>().ReverseMap();

			CreateMap<StringValueInfo, StringValue>().ReverseMap();			
		}
    }
}
