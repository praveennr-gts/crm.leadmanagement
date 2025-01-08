using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.StripePayments;
using Gabriels.CRM.DataAccessLayer.Entities.StripePayments;

namespace Gabriels.CRM.BusinessLayer.StripePayments
{
    public class StripePaymentsMapperProfile : Profile
    {
        public StripePaymentsMapperProfile()
        {
            CreateMap<StripePaymentInfo, StripePayment>()
                .ForMember(dst => dst.PackageType, map => map.MapFrom(src => src.PaymentType.Trim()))
                .ForMember(dst => dst.Cost, map => map.MapFrom(src => (double)src.Cost)).ReverseMap();

            CreateMap<PaymentLogInfo, PaymentLog>().ReverseMap();
            CreateMap<ProductSubscriptionInfo, ProductSubscription>();
        }
    }
}
