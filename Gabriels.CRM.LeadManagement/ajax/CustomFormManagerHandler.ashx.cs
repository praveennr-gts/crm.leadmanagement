using Gabriels.CRM.LeadManagement;
using System;
using System.Threading.Tasks;
using System.Web.SessionState;

namespace LeadManagement.ajax
{
	/// <summary>
	/// Summary description for CustomFormManagerHandler
	/// </summary>
	public class CustomFormManagerHandler : AjaxHandler, IReadOnlySessionState
	{
		private const string ViewAll = "ViewAll";
		private const string PushCustomFormSubmission = "PushCustomFormSubmission";

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			switch (action)
			{
				case ViewAll:
				{
					var customForms = FormController.GetFormConfigurations();
					return new ProcessActionResult
					{
						Status = true,
						Data = new {customForms}
					};
				}

				case PushCustomFormSubmission:
				{
					var status = FormController.PushCustomFormSubmission(
						ActionParameters.GetInt("IdCustomForm"),
						ActionParameters.GetString("SubmissionData"));
					return new ProcessActionResult
					{
						Status = status,
						Message = status ? string.Empty : "Error Processing Custom Form ",
						Data = null
					};
				}

				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}
		}
	}
}