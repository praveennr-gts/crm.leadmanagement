using Autofac;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.Common.Authorization;
using Module = Autofac.Module;


namespace Gabriels.CRM.ApplicationService
{
	public class ContactServiceModule : Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			builder.RegisterType<ContactsApiApplicationUserProvider>().As<IApplicationUserProvider>();
			builder.RegisterType<AccountBL>().As<IAccountBL>();
		}
	}
}