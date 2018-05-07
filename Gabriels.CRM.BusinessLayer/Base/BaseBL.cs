using System.Reflection;
using AutoMapper;

namespace Gabriels.CRM.BusinessLayer.Base
{
	public class BaseBL
	{
		protected static IMapper mapper;

		static BaseBL()
		{
			var mapperConfiguration = new MapperConfiguration(cfg =>
			{
				cfg.AddProfiles(Assembly.GetExecutingAssembly());
			});

			mapper = mapperConfiguration.CreateMapper();
		}
	}
}
