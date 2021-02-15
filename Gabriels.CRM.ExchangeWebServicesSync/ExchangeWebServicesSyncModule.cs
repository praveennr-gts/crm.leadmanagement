using Autofac;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.EWS;
using Gabriels.CRM.Common.Authorization;
using Module = Autofac.Module;

namespace Gabriels.CRM.ExchangeWebServicesSync
{
	public class ExchangeWebServicesSyncModule : Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			builder.RegisterType<ApplicationUserProvider>().As<IApplicationUserProvider>();
			builder.RegisterType<EWSContactsBL>().As<IEWSContactsBL>();
			builder.RegisterType<AccountBL>().As<IAccountBL>();

		}
	}
}
