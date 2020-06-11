using System;
using System.IO;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;
using Gabriels.CRM.LeadManagement;
using LeadManagement.Base;
using LeadManagement.Utilities;

namespace LeadManagement
{
	/// <summary>
	/// Summary description for ResourcesHandler
	/// </summary>
	public class ResourcesHandler : BaseHttpTaskAsyncHandler, IReadOnlySessionState
	{
		/// <summary>
		/// When overridden in a derived class, gets a value that indicates whether the task handler class instance can be reused for another asynchronous task.
		/// </summary>
		/// <returns>true if the handler can be reused; otherwise, false.  The default is false.</returns>
		public override bool IsReusable => true;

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
			// get the path to the requested file
			var resourceFilePath = context.Request.QueryString["file"];

			if (string.IsNullOrEmpty(resourceFilePath))
			{
				SendFileNotFoundResponse(context);
				return;
			}

			// map the file to an actual path
			resourceFilePath = System.Web.Hosting.HostingEnvironment.MapPath(string.Format("~/{0}", resourceFilePath));

			// if file doesn't exist
			if (resourceFilePath == null || !File.Exists(resourceFilePath))
			{
				SendFileNotFoundResponse(context);
				return;
			}

			// get the resource file contents
			var resourceFileContents = await GetResourceFile(resourceFilePath);

			// write the processed file contents
			context.Response.Write(resourceFileContents);
			// set mime type based on file extension
			context.Response.ContentType = GetMimeTypeFromExtension(Path.GetExtension(resourceFilePath));

			// set cache headers
			context.Response.Cache.SetExpires(DateTime.Now.AddDays(30));
			context.Response.Cache.SetCacheability(HttpCacheability.Public);
			context.Response.Cache.SetValidUntilExpires(true);
		}

		/// <summary>
		/// Helper method to get the processed resource file contents for the current user.
		/// </summary>
		/// <param name="resourceFilePath">The path to the resource file.</param>
		/// <returns>A string containing the processed contents of the file.</returns>
		public static async Task<string> GetResourceFile(string resourceFilePath)
		{
			// get the website for which we're processing the request
			var idWebsite = 0;

			// if the user is logged in, get the id website from the user
			var currentUser = AuthenticationManager.CurrentUser;
			if (currentUser != null)
			{
				idWebsite = currentUser.Website.IdWebsite;
			}

			// read the file
			using (var reader = File.OpenText(resourceFilePath))
			{
				// get the file contents async, process it, and return the result
				return WebsiteTranslations.ProcessText(idWebsite, await reader.ReadToEndAsync());
			}
		}

		private void SendFileNotFoundResponse(HttpContext context)
		{
			// set status to 404 Not Found, and end
			context.Response.StatusCode = 404;
			context.Response.End();
		}

		/// <summary>
		/// Helper method to return the mime type corresponding to a file extension.
		/// </summary>
		/// <param name="extension">The file extension for which to identify the mime type.</param>
		/// <returns>A <see cref="string"/> with the corresponding mime type for the requested <paramref name="extension"/></returns>
		public static string GetMimeTypeFromExtension(string extension)
		{
			switch (extension.ToLower())
			{
				case ".js":
					return "application/javascript";
				default:
					return "text/plain";
			}
		}
	}
}