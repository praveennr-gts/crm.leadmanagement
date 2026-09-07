using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Services.MediaCarouselSync.Configuration;
using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Gabriels.CRM.Services.MediaCarouselSync.Notifications
{
	public class EmailNotifier : IEmailNotifier
	{
		private readonly SyncServiceSettings _settings;

		public EmailNotifier(SyncServiceSettings settings)
		{
			_settings = settings;
		}

		public async Task SendAsync(string subject, string body)
		{
			if (!_settings.EmailEnabled)
			{
				ExceptionLogger.LogInfo(new CRMException(
					"EmailNotifier: notifications disabled — skipping send."));
				return;
			}

			if (_settings.EmailToAddresses == null || _settings.EmailToAddresses.Count == 0)
			{
				ExceptionLogger.LogInfo(new CRMException(
					"EmailNotifier: no recipients configured — skipping send."));
				return;
			}

			try
			{
				using (var message = new MailMessage())
				{
					message.From = new MailAddress(_settings.EmailFromAddress, _settings.EmailFromName);
					foreach (var to in _settings.EmailToAddresses)
					{
						message.To.Add(to);
					}
					message.Subject = subject;
					message.Body = body;
					message.IsBodyHtml = false;

					using (var client = new SmtpClient(_settings.EmailSmtpHost, _settings.EmailSmtpPort))
					{
						client.EnableSsl = _settings.EmailUseStartTls;
						client.DeliveryMethod = SmtpDeliveryMethod.Network;

						if (!string.IsNullOrEmpty(_settings.EmailUsername))
						{
							client.Credentials = new NetworkCredential(
								_settings.EmailUsername,
								_settings.EmailPassword);
						}

						// SmtpClient.SendMailAsync is available on .NET Framework 4.5+.
						await client.SendMailAsync(message).ConfigureAwait(false);
					}
				}

				ExceptionLogger.LogInfo(new CRMException(
					$"EmailNotifier: e-mail sent. Subject: {subject}"));
			}
			catch (Exception ex)
			{
				// Email failures must never crash the service — caller is expected to swallow,
				// but we log here regardless so failures are visible in the event log.
				ExceptionLogger.LogException(new CRMException(
					$"EmailNotifier: failed to send e-mail. Subject: {subject}", ex));
				throw;
			}
		}
	}
}
