using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Common.SAML;
using System;
using System.Collections.Generic;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Entities.Users;
using LeadManagement.Base;

namespace Gabriels.CRM.LeadManagement.SingleSignOn
{
	/// <summary>
	/// Summary description for SamlAuthenticationHandler
	/// </summary>
	public class SamlAuthenticationHandler : BaseHttpTaskAsyncHandler, IRequiresSessionState
	{
		/// <summary>
		/// When overridden in a derived class, gets a value that indicates whether the task handler class instance can be reused for another asynchronous task.
		/// </summary>
		/// <returns>true if the handler can be reused; otherwise, false.  The default is false.</returns>
		public override bool IsReusable => true;

		public IAccountBL AccountBL { get; set; }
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
			var currentUser = AuthenticationManager.CurrentUser;

			//relay state is not sent with dotloop
			//remove from check
			//SSO?ConsumerServiceUrl=http://resources.ggsir.com/&RelayState=&Issuer=http://resources.ggsir.com/wp-content/plugins/miniorange-saml-20-single-sign-on/
			if (context.Request["RelayState"] != null && 
			    context.Request["ConsumerServiceUrl"] != null &&
			    context.Request["Issuer"] != null)
			{
				context.Session["RelayState"] = context.Request.Params["RelayState"];
				context.Session["ConsumerServiceUrl"] = context.Request.Params["ConsumerServiceUrl"];
				context.Session["Issuer"] = context.Request.Params["Issuer"];
			}

			if (context.Session["RelayState"] == null || 
			    context.Session["ConsumerServiceUrl"] == null ||
			    context.Session["Issuer"] == null)
			{
				//error - what do we do here?
				var temp = (context.Session["RelayState"] ?? "RelayState") + Environment.NewLine;
				temp += (context.Session["ConsumerServiceUrl"] ?? "ConsumerServiceUrl") + Environment.NewLine;
				temp += (context.Session["Issuer"] ?? "Issuer") + Environment.NewLine;

				ExceptionLogger.LogInfo(new CRMException($"One of Session Variables set to null or doesn't exists {temp}."));

				context.Response.Redirect(AuthenticationManager.DefaultLoginPage);
				context.Response.End();
			}

			try
			{
				if (currentUser == null)
				{
					//this is not what we worry about as we assume the agent logs into docusign as direct link
					context.Response.Redirect($"{AuthenticationManager.DefaultLoginPage}?redirectUrl=SSO");
				}
				else
				{
					var lastName = currentUser.LastName;
					var firstName = currentUser.FirstName;
					var emailAddress = currentUser.Email;
					var userId = currentUser.Email;
					var assertionIssuer = context.Request.Url.GetLeftPart(UriPartial.Authority) + "/SSO";

					if (currentUser.Website.IdWebsite == 452)
					{
						//TODO: if kuperrealty will implement saml for other sso providers we need to verify provider type here - ConsumerServiceUrl? 
						var sso = await AccountBL.GetSSOLoginCredentialsAsync(SSOProvider.DotLoop);
						if (sso.IsValid)
						{
							lastName = sso.LastName;
							firstName = sso.FirstName;
							emailAddress = sso.EmailAddress;
							userId = sso.UserID;
						}

						//assertionIssuer = "http://connect.kuperrealty.com/SSO";
					}

					var samlAttributes = new Dictionary<string, string>
					{
						{"http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress", emailAddress},
						{"http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname", firstName},
						{"http://schemas.xmlsoap.org/ws/2005/05/identity/claims/surname", lastName}
					};

					// optional -- "http://schemas.account.docusign.com/ws/2015/09/identity/claims/accountid"  if we have DocuSign ID for the account associated with the user
					// optional - "http://schemas.account.docusign.com/ws/2015/09/identity/claims/permissionprofileid" 
					var certPath = System.Web.Hosting.HostingEnvironment.MapPath(@"~/App_Data/gabriels.cert.pfx") ??
					               string.Empty;
					var signingCert = new X509Certificate2(certPath, "irina");

					// Add base 64 encoded SAML Response to form for POST
					var nameId = userId;

					//should we load issuer data from db by currentUser - maybe later
					var samlRelay = context.Session["RelayState"].ToString();
					var consumerUrl = context.Session["ConsumerServiceUrl"].ToString();
					var audience = context.Session["Issuer"].ToString();

					//change to assertionIssuer ...
					var samlResponse = SAML20Assertion.CreateSAML20Response(
						assertionIssuer,
						5,
						audience,
						nameId,
						consumerUrl,
						samlAttributes,
						signingCert);

					//Before redirecting should we clear the context.Session keys
					context.Session["RelayState"] = null;
					context.Session["ConsumerServiceUrl"] = null;
					context.Session["Issuer"] = null;

					context.Response.Write($@"
						<html>
							<head><title></title></head>
							<body>
								<form id=""IdPFormRedirect"" action=""{consumerUrl}"" method=""POST"">
									<div style=""display: none"">
										<input id=""SAMLResponse"" name=""SAMLResponse"" type=""text"" value=""{samlResponse}"" />
										<input id=""RelayState"" name=""RelayState"" type=""text"" value=""{samlRelay}"" />
									</div>
								</form>

								<script>
									document.getElementById(""IdPFormRedirect"").submit();
								</script>
							</body>
						</html>");
				}
			}
			catch (ThreadAbortException threadAbortException)
			{
				ExceptionLogger.LogException(new CRMException(
					"SAML Authentication Handler try/catch block request", threadAbortException));
				context.Response.Redirect(AuthenticationManager.DefaultLoginPage);
			}
			catch (AuthenticationException authenticationException)
			{
				ExceptionLogger.LogException(new CRMException(
					"SAML Authentication Handler try/catch block request", authenticationException));
				context.Response.Redirect(AuthenticationManager.DefaultLoginPage);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					"SAML Authentication Handler try/catch block request", ex));
				context.Response.Redirect(AuthenticationManager.DefaultLoginPage);
			}
			finally
			{
				context.Response.Flush();
				context.Response.End();
			}
		}
	}
}
