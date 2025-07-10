using Gabriels.CRM.BusinessLayer.BrokerWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using LeadManagement.ajax;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.SessionState;

namespace Gabriels.CRM.LeadManagement.ajax.broker
{
	/// <summary>
	/// Summary description for MlsHandler
	/// </summary>
	public class MlsHandler : AjaxHandler, IReadOnlySessionState
	{
		private const string AddOffice = "AddOffice";
		private const string DeleteOffice = "DeleteOffice";
		private const string UpdateOffice = "UpdateOffice";
		private const string UpdateOfficeStatus = "UpdateOfficeStatus";
		private const string AddMLS = "AddMLS";
		private const string DeleteMLS = "DeleteMLS";
		private const string SetMLSActiveStatus = "SetMLSActiveStatus";

		public IMlsBL MlsBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			switch (action)
			{
				case AddOffice:
				{
					return new ProcessActionResult
					{
						Status = await MlsBL.AddOfficeAsync(
							ActionParameters.GetInt("IdMLS"),
							(List<StringValue>)LeadManagementHelper.Deserialize(
								ActionParameters.GetString("IdOffices"), typeof(List<StringValue>)))
					};
				}

				case DeleteOffice:
				{
					return new ProcessActionResult
					{
						Status = await MlsBL.DeleteOfficeAsync(
							ActionParameters.GetString("IdOffice"))
					};
				}

				case UpdateOffice:
				{
					return new ProcessActionResult
					{
						Status = await MlsBL.UpdateOfficeAsync(
							ActionParameters.GetInt("IdMLS"),
							ActionParameters.GetString("IdOffice"),
							ActionParameters.GetBool("OfficeStatus"))
					};
				}

				case UpdateOfficeStatus:
				{
					return new ProcessActionResult
					{
						Status = await MlsBL.UpdateOfficeStatusAsync(
							ActionParameters.GetString("IdOffice"),
							ActionParameters.GetBool("OfficeStatus"))
					};
				}

				case AddMLS:
				{
					return new ProcessActionResult
					{
						Status = await MlsBL.SaveMlsAsync(
							ActionParameters.GetInt("IdMLS"),
							ActionParameters.GetString("MlsName"),
							ActionParameters.GetBoolOrNull("IsNewMls") ?? false)
					};
				}

				case DeleteMLS:
				{
					return new ProcessActionResult
					{
						Status = await MlsBL.DeleteMlsAsync(ActionParameters.GetInt("IdMLS"))
					};
				}

				case SetMLSActiveStatus:
				{
					return new ProcessActionResult
					{
						Status = await MlsBL.SetMlsActiveStatusAsync(
							ActionParameters.GetInt("IdMLS"),
							ActionParameters.GetBool("IsActive"))
					};
				}

				default:
					throw new Exception($"Action implementation is missing for {action}.");
			}
		}
	}
}
