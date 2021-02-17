using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.LeadManagement;
using LeadManagement.Base;

namespace LeadManagement.ajax.utility
{
	public partial class AccountUrlHandler : BaseHttpTaskAsyncHandler
	{
		public IAccountUrlBL AccountUrlBL { get; set; }

		public override bool IsReusable => true;

		public override void ProcessRequest(HttpContext context)
		{
			throw new Exception("The ProcessRequest method has no implementation.");
		}

#pragma warning disable 1998
		public override async Task ProcessRequestAsync(HttpContext context)
#pragma warning restore 1998
		{
			var result = LeadManagementHelper.Serialize(new Dictionary<string, string>
			{
				{nameof(AccountUrlBL.GetLoginPingUrl), AccountUrlBL.GetLoginPingUrl()},
				{nameof(AccountUrlBL.GetLoginAuthenticateUrl), AccountUrlBL.GetLoginAuthenticateUrl()},
				{nameof(AccountUrlBL.GetLogoutUrl), AccountUrlBL.GetLogoutUrl()}
			});

			context.Response.Write(result);
			context.Response.End();
		}
	}
}