using Autofac;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Authorization;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Module = Autofac.Module;

namespace Gabriels.CRM.BusinessLayer
{
	public class BusinessLayerModule : Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			builder.RegisterType<TimeZoneBL>().As<ITimeZoneBL>();
			builder.RegisterType<AccountBL>().As<IAccountBL>();
			builder.RegisterType<ConfigurationBL>().As<IConfigurationBL>();
			builder.RegisterType<AuthorizationBL>().As<IAuthorizationBL>();
		}
	}
}
