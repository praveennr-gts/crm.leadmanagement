using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.PrintManager;
using Gabriels.CRM.DataAccessLayer.Entities.PrintManager;

namespace Gabriels.CRM.BusinessLayer.PrintManager
{
	public class PrintManagerMapper : Profile
	{
		public PrintManagerMapper()
		{
			CreateMap<PrintOrderInfo, PrintOrder>();
		}
	}
}
