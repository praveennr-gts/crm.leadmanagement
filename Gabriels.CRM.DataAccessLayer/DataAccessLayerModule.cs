using System.Reflection;
using Autofac;
using Gabriels.CRM.DataAccessLayer.Account;
using Gabriels.CRM.DataAccessLayer.TimeZone;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using Gabriels.CRM.DataAccessLayerContracts.TimeZone;
using Module = Autofac.Module;

namespace Gabriels.CRM.DataAccessLayer
{
	public class DataAccessLayerModule : Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			builder.RegisterAssemblyTypes(Assembly.GetExecutingAssembly()).AsImplementedInterfaces();
		}
	}
}
