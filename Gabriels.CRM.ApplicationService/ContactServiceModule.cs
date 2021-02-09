using Autofac;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Contacts.Api;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.ContextDataProvider;
using Module = Autofac.Module;

namespace Gabriels.CRM.ApplicationService
{
	public class ContactServiceModule : Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			builder.RegisterType<AccountBL>().AsSelf().As<IAccountBL>();
			builder.RegisterType<ContactsApiBL>().As<IContactsApiBL>();
			builder.RegisterType<DynamicDataProviderFactory>().As<IDynamicDataProviderFactory>();
		}
	}
}
