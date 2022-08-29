using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public class ContentManagementBL : BaseBL, IContentManagementBL
	{
		private readonly IContentManagementDAL _contentManagementDAL;

		public ContentManagementBL(IContentManagementDAL contentManagementDAL)
		{
			_contentManagementDAL = contentManagementDAL;
		}
	}
}
