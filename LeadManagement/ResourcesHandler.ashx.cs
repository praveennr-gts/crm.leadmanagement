using System;
using System.IO;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;
using LeadManagement.Utilities;

namespace LeadManagement
{
	/// <summary>
	/// Summary description for ResourcesHandler
	/// </summary>
	public class ResourcesHandler : HttpTaskAsyncHandler, IReadOnlySessionState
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
			var filePath = context.Request.QueryString["file"];

			if (string.IsNullOrEmpty(filePath))
			{
				SendFileNotFoundResponse(context);
				return;
			}

			// map the file to an actual path
			filePath = context.Server.MapPath(filePath);

			// if file doesn't exist
			if (!File.Exists(filePath))
			{
				SendFileNotFoundResponse(context);
				return;
			}

			// get the website for which we're processing the request
			var idWebsite = 0;

			// if the user is logged in, get the id website from the user
			var currentUser = ApplicationUser.Current;
			if (currentUser != null)
			{
				idWebsite = currentUser.Website.IdWebsite;
			}

			// read the file
			using (var reader = File.OpenText(filePath))
			{
				// get the file contents async
				var fileContents = await reader.ReadToEndAsync();

				// write the processed file contents
				context.Response.Write(WebsiteTranslations.ProcessText(idWebsite, fileContents));
				// set mime type based on file extension
				context.Response.ContentType = GetMimeTypeFromExtension(Path.GetExtension(filePath));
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