using System;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.ajax
{
	public class UserHandler : AjaxHandler
	{
		private const string CanLoginAs = "CanLoginAs";

		public IAccountBL AccountBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			switch (action)
			{
				case CanLoginAs:
				{
					var result = await AccountBL.CanLoginAsAsync(ActionParameters.GetInt("idAppUser"));
					
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							result = result
						}
					};
				}
				default:
					throw new Exception($"Action implementation is missing for {action}.");
			}
		}
	}
}