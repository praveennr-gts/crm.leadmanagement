using Autofac;
using Module = Autofac.Module;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.BusinessLayer.EWS;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Account;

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
