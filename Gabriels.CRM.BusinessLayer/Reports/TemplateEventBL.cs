using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Reports;

namespace Gabriels.CRM.BusinessLayer.Reports
{
	public class TemplateEventBL : BaseBL, ITemplateEventBL
	{
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly ITemplateEventDAL _templateEventDAL;


		public TemplateEventBL(IApplicationUserProvider applicationUserProvider, ITemplateEventDAL templateEventDAL)
		{
			_applicationUserProvider = applicationUserProvider;
			_templateEventDAL = templateEventDAL;
		}
		public async Task LogTemplateEventAsync(int idEventType, int idTemplate)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			await _templateEventDAL.LogTemplateEventAsync(user.CurrentContext.IdAppUserContext, idEventType, idTemplate);

		}
	}
}
