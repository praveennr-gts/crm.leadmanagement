using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Account.AdminTool
{
	public class AdminToolToken : IBusinessEntity
	{
		public string Token { get; set; }
		public string BaseUrl { get; set; }
	}
}