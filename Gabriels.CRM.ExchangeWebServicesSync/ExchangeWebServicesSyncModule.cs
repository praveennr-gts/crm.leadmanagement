using Autofac;
using Module = Autofac.Module;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.BusinessLayer.Contacts.EWS;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Gabriels.CRM.BusinessLayer.Contacts;

namespace Gabriels.CRM.ExchangeWebServicesSync
{
	public class ExchangeWebServicesSyncModule : Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			builder.RegisterType<ApplicationUserProvider>().As<IApplicationUserProvider>();
			builder.RegisterType<EWSContactsBL>().As<IEWSContactsBL>();
			// builder.RegisterType<ContactsBL>().As<IContactsDAL>();

		}
	}
}
