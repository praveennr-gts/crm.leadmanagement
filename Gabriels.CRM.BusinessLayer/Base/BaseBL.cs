using System.Reflection;
using AutoMapper;

namespace Gabriels.CRM.BusinessLayer.Base
{
	public class BaseBL
	{
		protected const string DateFormat = "M/d/yyyy";
		protected const string TimeFormat = "hh:mm tt";
		protected const string DateTimeFormat = "M/d/yyyy h:mm:ss tt";

		protected static IMapper Mapper;

		static BaseBL()
		{
			var mapperConfiguration = new MapperConfiguration(cfg =>
			{
				cfg.AddProfiles(Assembly.GetExecutingAssembly());
			});

			Mapper = mapperConfiguration.CreateMapper();
		}
	}
}
