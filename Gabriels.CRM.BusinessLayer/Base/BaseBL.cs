using System;
using System.IO;
using System.Reflection;
using System.Text;
using AutoMapper;

namespace Gabriels.CRM.BusinessLayer.Base
{
	public class BaseBL
	{
		protected const string DateFormat = "M/d/yyyy";
		protected const string TimeFormat = "hh:mm tt";
		protected const string DateTimeFormat = "M/d/yyyy h:mm:ss tt";
		protected const string DateTimeFormatWithoutSecond = "M/d/yyyy h:mm tt";

		protected static IMapper Mapper;

		static BaseBL()
		{

			var mapperConfiguration = new MapperConfiguration(cfg =>
			{
				cfg.AddMaps(Assembly.GetExecutingAssembly());
			});

			Mapper = mapperConfiguration.CreateMapper();


			try
			{
			}
			catch (ReflectionTypeLoadException ex)
			{
				StringBuilder sb = new StringBuilder();
				foreach (Exception exSub in ex.LoaderExceptions)
				{
					sb.AppendLine(exSub.Message);
					FileNotFoundException exFileNotFound = exSub as FileNotFoundException;
					if (exFileNotFound != null)
					{
						if (!string.IsNullOrEmpty(exFileNotFound.FusionLog))
						{
							sb.AppendLine("Fusion Log:");
							sb.AppendLine(exFileNotFound.FusionLog);
						}
					}
					sb.AppendLine();
				}
				string errorMessage = sb.ToString();
				//Display or log the error based on your application.
			}
		}
	}
}
