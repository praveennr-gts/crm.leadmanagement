using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Services;
using System.Text;
using System.Web;

// ReSharper disable once CheckNamespace
namespace Gabriels.CRM.LeadManagement
{
	public class CustomCookieHandler : CookieHandler
	{
		/// <summary>The default chunk size of 2000 characters.</summary>
		public const int DefaultChunkSize = 2000;
		/// <summary>The minimum chunk size of 1000 characters.</summary>
		public const int MinimumChunkSize = 1000;
		private int _chunkSize;

		/// <summary>Initializes a new instance of the <see cref="T:System.IdentityModel.Services.ChunkedCookieHandler" /> class that uses the default chunk size.</summary>
		public CustomCookieHandler()
		  : this(2000)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IdentityModel.Services.ChunkedCookieHandler" /> class that uses a specified chunk size.</summary>
		/// <param name="chunkSize">The chunk size that will be used to write cookies.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		/// <paramref name="chunkSize" />' is less than the minimum chunk size of 1000 (<see cref="F:System.IdentityModel.Services.ChunkedCookieHandler.MinimumChunkSize" />).</exception>
		public CustomCookieHandler(int chunkSize)
		{
			this._chunkSize = chunkSize;
		}

		/// <summary>Gets the chunk size used by the current instance.</summary>
		/// <returns>The chunk size, in bytes.</returns>
		public int ChunkSize
		{
			get
			{
				return this._chunkSize;
			}
		}

		protected override void DeleteCore(
		  string name,
		  string path,
		  string domain,
		  HttpContext context)
		{
			this.DeleteInternal(name, path, domain, context.Request.Cookies, context.Response.Cookies);
		}

		internal void DeleteInternal(
		  string name,
		  string path,
		  string domain,
		  HttpCookieCollection requestCookies,
		  HttpCookieCollection responseCookies)
		{
			foreach (HttpCookie cookieChunk in this.GetCookieChunks(name, requestCookies))
			{
				HttpCookie cookie = new HttpCookie(cookieChunk.Name, (string)null);
				cookie.Path = path;
				cookie.Expires = DateTime.UtcNow.AddDays(-1.0);
				if (!string.IsNullOrEmpty(domain))
					cookie.Domain = domain;
				responseCookies.Set(cookie);
			}
		}

		private IEnumerable<KeyValuePair<string, string>> GetCookieChunks(
		  string baseName,
		  string cookieValue)
		{
			int chunksRequired = CeilingDivide(cookieValue.Length, this._chunkSize);
			for (int i = 0; i < chunksRequired; ++i)
				yield return new KeyValuePair<string, string>(CustomCookieHandler.GetChunkName(baseName, i), cookieValue.Substring(i * this._chunkSize, Math.Min(cookieValue.Length - i * this._chunkSize, this._chunkSize)));
		}

		private IEnumerable<HttpCookie> GetCookieChunks(
		  string baseName,
		  HttpCookieCollection cookies)
		{
			int chunkIndex = 0;
			HttpCookie cookie;
			for (string chunkName = CustomCookieHandler.GetChunkName(baseName, chunkIndex); (cookie = cookies[chunkName]) != null; chunkName = CustomCookieHandler.GetChunkName(baseName, ++chunkIndex))
				yield return cookie;
		}

		protected override byte[] ReadCore(string name, HttpContext context)
		{
			return this.ReadInternal(name, context.Request.Cookies);
		}

		internal byte[] ReadInternal(string name, HttpCookieCollection requestCookies)
		{
			StringBuilder stringBuilder = (StringBuilder)null;
			foreach (HttpCookie cookieChunk in this.GetCookieChunks(name, requestCookies))
			{
				if (stringBuilder == null)
					stringBuilder = new StringBuilder();
				stringBuilder.Append(cookieChunk.Value);
			}
			if (stringBuilder != null)
				return Convert.FromBase64String(stringBuilder.ToString());
			return (byte[])null;
		}

		protected override void WriteCore(
		  byte[] value,
		  string name,
		  string path,
		  string domain,
		  DateTime expirationTime,
		  bool secure,
		  bool httpOnly,
		  HttpContext context)
		{
			this.WriteInternal(value, name, path, domain, expirationTime, secure, httpOnly, context.Request.Cookies, context.Response.Cookies);
		}

		internal void WriteInternal(
		  byte[] value,
		  string name,
		  string path,
		  string domain,
		  DateTime expirationTime,
		  bool secure,
		  bool httpOnly,
		  HttpCookieCollection requestCookies,
		  HttpCookieCollection responseCookies)
		{
			string base64String = Convert.ToBase64String(value);
			this.DeleteInternal(name, path, domain, requestCookies, responseCookies);
			foreach (KeyValuePair<string, string> cookieChunk in this.GetCookieChunks(name, base64String))
			{
				HttpCookie cookie = new HttpCookie(cookieChunk.Key, cookieChunk.Value);
				cookie.Secure = secure;
				cookie.HttpOnly = httpOnly;
				cookie.Path = path;
				cookie.SameSite = SameSiteMode.None;
				if (!string.IsNullOrEmpty(domain))
					cookie.Domain = domain;
				if (expirationTime != DateTime.MinValue)
					cookie.Expires = expirationTime;
				responseCookies.Set(cookie);
			}
		}

		private static string GetChunkName(string baseName, int chunkIndex)
		{
			if (chunkIndex != 0)
				return baseName + chunkIndex.ToString((IFormatProvider)CultureInfo.InvariantCulture);
			return baseName;
		}

		private static int CeilingDivide(int dividend, int divisor)
		{
			int num1 = dividend % divisor;
			int num2 = dividend / divisor;
			if (num1 > 0)
				++num2;
			return num2;
		}
	}
}