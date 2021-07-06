using Gabriels.CRM.LeadManagement;
using System;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;
using Gabriels.CRM.BusinessLayer.CustomWidgets;
using System.Linq;

namespace LeadManagement.ajax
{
    /// <summary>
    /// Summary description for WidgetHandler
    /// </summary>
    public class WidgetHandler : AjaxHandler, IReadOnlySessionState
    {
        internal const string ViewAll = "ViewAll";
        internal const string UpdateWidget = "UpdateWidget";

        private const string Detail = "Detail";
        public ICustomWidgetBL CustomWidgetBL { get; set; }
#pragma warning disable 1998
        public override async Task<ProcessActionResult> GetActionResult(string action)
#pragma warning restore 1998
        {
            switch (action)
            {
                case ViewAll:
                {
                    var widgets = await CustomWidgetBL.GetCustomWidgetConfigurationsAsnyc();
                    return new ProcessActionResult
                    {
                        Status = true,
                        Data = new
                        {
                            widgets = widgets?.ToArray(),
                            ServiceUrl = LeadManagementHelper.FileServiceUrl
                        }
                    };
                }

                case Detail:
                {
                    if (ActionParameters.GetInt("IdCustomWidgetTemplate") == 0)
                    {
                        HandleError((int) HttpStatusCode.InternalServerError, "Invalid parameters");
                        break;
                    }

                    var widget = await CustomWidgetBL.GetCustomWidgetByIdWidgetTemplateAsnyc(ActionParameters.GetInt("IdCustomWidgetTemplate"));

                    return new ProcessActionResult
                    {
                        Status = widget != null,
                        Data = new {widget}
                    };
                }

                case UpdateWidget:
                {
                    if (ActionParameters.GetInt("IdCustomWidget") == 0)
                    {
                        HandleError((int) HttpStatusCode.InternalServerError, "Invalid parameters");
                        break;
                    }

                    var status = await CustomWidgetBL.UpdateCustomWidgetbyIdAsync(
                        ActionParameters.GetInt("IdCustomWidget"),
                        ActionParameters.GetString("WidgetConfiguration"));

                    return new ProcessActionResult
                    {
                        Status = status,
                        Message = status ? string.Empty : "Success updating widget configuration",
                        Data = null
                    };
                }

                default:
                {
                    throw new Exception($"Action implementation is missing for {action}.");
                }
            }

            if (!HttpContext.Current.Response.IsClientConnected)
            {
                return new ProcessActionResult
                {
                    Status = false,
                    Message = "Error Processing Widget - Client is not connected."
                };
            }

            return new ProcessActionResult
            {
                Status = false,
                Message = "Error Processing Widget."
            };
        }
    }
}