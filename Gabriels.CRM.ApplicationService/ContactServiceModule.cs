using Autofac;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.DataAccessLayer.Contacts.Api.Getters;
using Gabriels.CRM.DataAccessLayer.Contacts.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Api.Getters;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Utilities;
using Module = Autofac.Module;

namespace Gabriels.CRM.ApplicationService
{
	public class ContactServiceModule : Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			builder.RegisterType<AccountBL>().As<IAccountBL>();
			builder.RegisterType<ContactsBL>().As<IContactsBL>();
			builder.RegisterType<DynamicDataProviderFactory>().As<IDynamicDataProviderFactory>();
			builder.RegisterType<ApplicationUserProvider>().As<IApplicationUserProvider>();
			builder.RegisterType<ContactsApiGetter>().As<IContactsApiGetter>();
			builder.RegisterType<ScrollApiUtility>().As<IScrollApiUtility>();
			//builder.RegisterType<ContactsApiApplicationUserProvider>().As<IApplicationUserProvider>();
		}
	}
}
