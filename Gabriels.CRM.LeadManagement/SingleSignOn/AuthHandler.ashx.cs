using Gabriels.CRM.BusinessLayer.Entities.Users;
using LeadManagement.Base;
using System;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Entities.SSOUrlProvider;
using Gabriels.CRM.BusinessLayer.SSOUrlProvider;

namespace Gabriels.CRM.LeadManagement.SingleSignOn
{
	/// <summary>
	/// Summary description for AuthHandler
	/// </summary>
	public class AuthHandler : BaseHttpTaskAsyncHandler, IReadOnlySessionState
	{
		/// <summary>
		/// When overridden in a derived class, gets a value that indicates whether the task handler class instance can be reused for another asynchronous task.
		/// </summary>
		/// <returns>true if the handler can be reused; otherwise, false.  The default is false.</returns>
		public override bool IsReusable => true;
		public IAccountBL AccountBL { get; set; }
		public ISSOUrlProviderBL SSOUrlProviderBL { get; set; }

		/// <summary>
		/// When overridden in a derived class, provides code that handles a synchronous task.
		/// </summary>
		/// <param name="context">The HTTP context.</param>
		/// <exception cref="T:System.NotSupportedException">The method is implemented but does not provide any default handling for synchronous tasks.</exception>
		public override void ProcessRequest(HttpContext context)
		{
			throw new Exception("The ProcessRequest method has no implementation.");
		}

		/// <summary>
		/// When overridden in a derived class, provides code that handles an asynchronous task.
		/// </summary>
		/// <returns>The asynchronous task.</returns>
		/// <param name="context">The HTTP context.</param>
		public override async Task ProcessRequestAsync(HttpContext context)
		{

			SSOCredentials loginSSO;
			string ssoTypeDisplay;

			var url = $"{AuthenticationManager.GetHttpExtension(context.Request.IsSecureConnection)}{context.Request.Url.Host}/ajax/UserHandler.ashx";
			const int version = 5326;

			var currentUser = AuthenticationManager.CurrentUser;
			if (currentUser == null)
			{
				//this is not what we worry about as we assume the agent logs into docusign as direct link
				context.Response.Redirect($"{AuthenticationManager.DefaultLoginPage}?redirectUrl=home");
				context.Response.End();
				return;
			}

			var ssoType = context.Request.QueryString["type"];

			switch (ssoType)
			{
				case "toolkitcma":
				{
					ssoTypeDisplay = "Toolkit CMA";
					loginSSO = await AccountBL.GetSSOLoginCredentialsAsync(SSOProvider.ToolkitCMA);

					SubmitToolkitCmaLoginForm(context, version, loginSSO);
					return;
				}
				case "xpressdocs":
				{
					ssoTypeDisplay = "Xpressdocs";
					loginSSO = await AccountBL.GetSSOLoginCredentialsAsync(SSOProvider.XpressDocs);

					SubmitXpressDocsLoginForm(context, version, loginSSO);
					return;
				}

				case "listhub":
				{
					ssoTypeDisplay = "ListHub";
					loginSSO = await AccountBL.GetSSOLoginCredentialsAsync(SSOProvider.ListHub);

					var listHubUrl = SSOUrlProviderBL.GetListHubRedirectUrl(loginSSO);
					if (!string.IsNullOrEmpty(listHubUrl))
					{
						context.Response.Redirect(listHubUrl);
						context.Response.End();
						return;
					}

					TreatInvalidSSOLogin(context, version, ssoTypeDisplay, url);
					return;
				}
				case "olr":
				{
					ssoTypeDisplay = "OLR";
					loginSSO = await AccountBL.GetSSOLoginCredentialsAsync(SSOProvider.OLR);
					string token = JsonWebToken.GenerateToken(loginSSO.OLRAgentId);
					var olrUrl = SSOUrlProviderBL.GetOlrRedirectUrl(loginSSO, token);
					if (!string.IsNullOrEmpty(olrUrl))
					{
						context.Response.Redirect(olrUrl);
						context.Response.End();
						return;
					}

					TreatInvalidSSOLogin(context, version, ssoTypeDisplay, url);
					return;
				}
				case "cloudcma":
				{
					ssoTypeDisplay = "CloudCMA";
					loginSSO = await AccountBL.GetSSOLoginCredentialsAsync(SSOProvider.CloudCMA);

					var cloudCmaRedirectUrl = SSOUrlProviderBL.GetCloudCmaRedirectUrl(loginSSO);
					if (!string.IsNullOrEmpty(cloudCmaRedirectUrl))
					{
						context.Response.Redirect(cloudCmaRedirectUrl);
						context.Response.End();
						return;
					}

					TreatInvalidSSOLogin(context, version, ssoTypeDisplay, url);
					return;
				}
			}
		}

		private static void SubmitToolkitCmaLoginForm(HttpContext context, int version, SSOCredentials loginSSO)
		{
			context.Response.Write(string.Format($@"<html>
				<head><title></title></head>
				<body>
					<script src=""/includes/js/application.min.js?v=""{version}"" type=""text/javascript""></script>
					<script src=""/includes/js/custom/extension.js?v==""{version}"" type=""text/javascript""></script>

					<script language=""JavaScript"" src=""http://www.toolkitcma.com/signuplink/asu.js""></script>
					<form action=""http://www.toolkitcma.com/signuplink/"" method=""POST"" id=""form_sso"">
						<input type=""hidden"" name=""login"" value=""{loginSSO.Login}"">
						<input type=""hidden"" name=""cid"" value=""{loginSSO.CompanyID}"">
						<input type=""hidden"" name=""userid"" value=""{loginSSO.UserID}"">
						<input type=""hidden"" name=""firstname"" value=""{loginSSO.FirstName}"">
						<input type=""hidden"" name=""lastname"" value=""{loginSSO.LastName}"">
						<input type=""hidden"" name=""emailaddress"" value=""{loginSSO.EmailAddress}"">
						<input type=""hidden"" name=""officename"" value=""{loginSSO.OfficeName}"">
						<input type=""hidden"" name=""officeaddress"" value=""{loginSSO.OfficeAddress1}"">
						<input type=""hidden"" name=""officecity"" value=""{loginSSO.OfficeCity}"">
						<input type=""hidden"" name=""officestate"" value=""{loginSSO.OfficeState}"">
						<input type=""hidden"" name=""officezip"" value=""{loginSSO.OfficeZip}"">
						<input type=""hidden"" name=""officephone"" value=""{loginSSO.OfficePhone}"">
						<input type=""hidden"" name=""officefax"" value=""{loginSSO.OfficeFax}"">
						<input type=""hidden"" name=""cellphonemobile"" value=""{loginSSO.CellPhoneMobile}"">
						<input type=""hidden"" name=""agent_photo"" value=""{loginSSO.AgentPhoto}"">
					</form>

					<script>
						document.getElementById(""form_sso"").submit();
					</script>
				</body>
			</html>"));

			context.Response.Flush();
			context.Response.End();
		}

		private static void SubmitXpressDocsLoginForm(HttpContext context, int version, SSOCredentials loginSSO)
		{
			context.Response.Write(string.Format($@"<html>
				<head><title></title></head>
				<body>
					<script src=""/includes/js/application.min.js?v=""{version}"" type=""text/javascript""></script>
					<script src=""/includes/js/custom/extension.js?v==""{version}"" type=""text/javascript""></script>

					<script language=""JavaScript"" src=""http://www.toolkitcma.com/signuplink/asu.js""></script>
					<form name=""Xpressdocslink"" action=""https://www.Xpressdocs.com/next/default_link.php"" method=""post"" id=""form_sso"">
						<input type=""hidden"" name=""company"" value=""{loginSSO.CompanyID}"">
						<input type=""hidden"" name=""officeid"" value=""{loginSSO.OfficeID}"">
						<input type=""hidden"" name=""userid"" value=""{loginSSO.UId}"">
						<input type=""hidden"" name=""usertype"" value=""{loginSSO.UserType}"">
						<input type=""hidden"" name=""firstname"" value=""{loginSSO.FirstName}"">
						<input type=""hidden"" name=""lastname"" value=""{loginSSO.LastName}"">
						<input type=""hidden"" name=""email"" value=""{loginSSO.EmailAddress}"">
						<input type=""hidden"" name=""officename"" value=""{loginSSO.OfficeName}"">
						<input type=""hidden"" name=""officeaddress1"" value=""{loginSSO.OfficeAddress1}"">
						<input type=""hidden"" name=""officecity"" value=""{loginSSO.OfficeCity}"">
						<input type=""hidden"" name=""officestate"" value=""{loginSSO.OfficeState}"">
						<input type=""hidden"" name=""officezip"" value=""{loginSSO.OfficeZip}"">
						<input type=""hidden"" name=""officephone"" value=""{loginSSO.OfficePhone}"">
						<input type=""hidden"" name=""officecountry"" value=""{loginSSO.OfficeCountry}"">
						<input type=""hidden"" name=""directphone"" value=""{loginSSO.CellPhoneMobile}"">
						<input type=""hidden"" name=""headshot_url"" value=""{loginSSO.AgentPhoto}"">
					</form>

					<script>
						document.getElementById(""form_sso"").submit();
					</script>
				</body>
			</html>"));

			context.Response.Flush();
			context.Response.End();
		}

		private static void TreatInvalidSSOLogin(HttpContext context, int version, string ssoTypeDisplay, string url)
		{
			context.Response.Write(string.Format($@"<html>
						<head><title></title>
							<link href=""/includes/css/application.css"" media=""screen"" rel=""stylesheet"" type=""text/css"" />
						</head>
						<body id=""pageContent"">
							<script src=""/includes/js/application.min.js?v=""{version}"" type=""text/javascript""></script>
							<script src=""/includes/js/custom/extension.js?v=""{version}"" type=""text/javascript""></script>					 

							<div class=""row"">
								<div class=""col-md-6"">
									<div class=""box"">
										<div class=""box-header"">
											<span class=""title""><i class=""icon-warning-sign""></i>There was a problem logging you to {ssoTypeDisplay}. Please, submit your name, email, office name to our technical support team.</span>
										</div>
										<div class=""box-content"">
											<form class=""form-horizontal fill-up"" id=""frmFillup"">
												<input type=""hidden"" name=""ssotype"" value=""{ssoTypeDisplay}"" />
												<div class=""padded"">
													<div class=""form-group"">
														<label class=""control-label col-lg-2"">Name</label>
														<div class=""col-lg-10"">
															<input type=""text"" class=""validate[required]"" data-prompt-position=""topLeft"" data-errormessage-value-missing=""First Name is required!"" name=""name"" />
														</div>
													</div>
													<div class=""form-group"">
														<label class=""control-label col-lg-2"">Email</label>
														<div class=""col-lg-10"">
															<input type=""text"" class=""validate[required]"" data-prompt-position=""topLeft"" data-errormessage-value-missing=""Email is required!"" name=""email"">
														</div>
													</div>
													<div class=""form-group"">
														<label class=""control-label col-lg-2"">Office Name</label>
														<div class=""col-lg-10"">
															<input type=""text"" class=""validate[required]"" data-prompt-position=""topLeft"" data-errormessage-value-missing=""Office Name is required!"" name=""officename"">
														</div>
													</div>
													<div class=""form-group"">
														<label class=""control-label col-lg-2"">Comments</label>
														<div class=""col-lg-10"">
															<textarea placeholder=""Comments"" rows=""6"" name=""comments""></textarea>
														</div>
													</div>
												</div>
												<div class=""form-actions"" style=""padding-right: 10px;"">
													<button type=""button"" class=""btn btn-blue email"">Submit</button>
													<button type=""button"" class=""btn btn-default"">Cancel</button>
												</div>
											</form>
										</div>
									</div>
								</div>
							</div>
						</body>
					</html>"));
			context.Response.Flush();

			context.Response.ContentType = "application/x-javascript";
			context.Response.Write("<script type=\"text/javascript\">");

			context.Response.Write("$(document).ready(function () {");
			context.Response.Write("	$('.email').on('click', saveFillup);");
			context.Response.Write("	$('input[type=text]').on('click', function () {");
			context.Response.Write("		$('#frmFillup').validationEngine('hide');");
			context.Response.Write("	});");
			context.Response.Write("});");

			context.Response.Write("function saveFillup() {");

			context.Response.Write("	if ($('#frmFillup').validationEngine('validate')) {");

			context.Response.Write("		var params = {");
			context.Response.Write("			name: $(\"input[name = 'name']\").val(),");
			context.Response.Write("			email: $(\"input[name = 'email']\").val(),");
			context.Response.Write("			officename: $(\"input[name = 'officename']\").val(),");
			context.Response.Write("			ssotype: $(\"input[name = 'ssotype']\").val(),");
			context.Response.Write("			comments: $(\"[name = 'comments']\").val()");
			context.Response.Write("		};");

			context.Response.Write("		$.ajax({");
			context.Response.Write($"			url: '{url}',");
			context.Response.Write("			type: 'POST',");
			context.Response.Write("			data: { 'action': 'SendSSOLoginData', 'params': JSON.stringify(params) },");
			context.Response.Write("			dataType: 'json',");
			context.Response.Write("			success: function (response) {");
			context.Response.Write("				if (response.Status)");
			context.Response.Write(
				$"					Growl.success({{ title: '{ssoTypeDisplay} Login', text: '{ssoTypeDisplay} login support request has been successfully sent to our tech team.'}});");
			context.Response.Write("				else");
			context.Response.Write(
				$"					Growl.error({{ title: '{ssoTypeDisplay} Login', text: '{ssoTypeDisplay} login support request has been successfully sent to our tech team.'}});");
			context.Response.Write("			}");
			context.Response.Write("		}).error(function (err, ajaxOptions, thrownError) {");
			context.Response.Write("			console.log(err);");
			context.Response.Write("		});");

			context.Response.Write("	}");

			context.Response.Write("}");
			context.Response.Write("</script>");

			context.Response.Flush();
			context.Response.End();
		}
	}
}