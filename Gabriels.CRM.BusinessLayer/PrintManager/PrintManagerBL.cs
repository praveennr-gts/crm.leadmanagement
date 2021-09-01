using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.PrintManager;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.PrintManager;

namespace Gabriels.CRM.BusinessLayer.PrintManager
{
	public class PrintManagerBL : BaseBL, IPrintManagerBL
	{
		private readonly IPrintManagerDAL _printManagerDAL;
		private readonly ITimeZoneBL _timeZoneBL;
		private readonly IApplicationUserProvider _applicationUserProvider;

		public PrintManagerBL(IPrintManagerDAL printManagerDAL)
		{
			_printManagerDAL = printManagerDAL;
		}

		public PrintManagerBL(IPrintManagerDAL printManagerDAL, ITimeZoneBL timeZoneBL, IApplicationUserProvider applicationUserProvider)
		{
			_printManagerDAL = printManagerDAL;
			_timeZoneBL = timeZoneBL;
			_applicationUserProvider = applicationUserProvider;
		}

		public async Task<bool> UpdatePrintOrderStatusAsync(int idPrintOrder)
		{
			return await _printManagerDAL.UpdatePrintOrderStatusAsync(idPrintOrder) > 0;
		}

		public async Task<IEnumerable<PrintOrder>> GetPrintOrdersAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _printManagerDAL.GetPrintOrdersAsync(user.CurrentContext.IdAccount, user.CurrentContext.IdAccountGroup, user.CurrentContext.IdAgent);

			foreach (var item in result)
			{
				item.Date = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(item.Date, user.UTCOffsetMinutes), "M/d/yyyy");
			}

			return Mapper.Map<IEnumerable<PrintOrder>>(result);
		}
	}
}
