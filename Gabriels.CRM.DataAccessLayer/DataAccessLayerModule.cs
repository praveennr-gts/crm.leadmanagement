using Autofac;
using Gabriels.CRM.DataAccessLayer.Account;
using Gabriels.CRM.DataAccessLayer.Authorization;
using Gabriels.CRM.DataAccessLayer.TimeZone;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using Gabriels.CRM.DataAccessLayerContracts.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.TimeZone;
using Module = Autofac.Module;

namespace Gabriels.CRM.DataAccessLayer
{
	public class DataAccessLayerModule : Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			builder.RegisterType<TimeZoneDAL>().As<ITimeZoneDAL>();
			builder.RegisterType<AccountDAL>().As<IAccountDAL>();
			builder.RegisterType<AuthorizationDAL>().As<IAuthorizationDAL>();
		}
	}
}
