using Gabriels.CRM.Services.MediaCarouselSync.Notifications;
using Gabriels.CRM.Services.MediaCarouselSync.Tests.Support;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.Services.MediaCarouselSync.Tests.Notifications
{
	/// <summary>
	/// The paths that must not reach an SMTP server.
	/// </summary>
	/// <remarks>
	/// Actually sending is not covered - that needs a mail server, and SmtpClient offers no seam
	/// worth introducing one for. What matters here is that a service configured without mail, or
	/// without anyone to mail, stays quiet instead of throwing inside a finished run.
	/// </remarks>
	[TestFixture]
	public class EmailNotifierTest
	{
		[Test]
		public void Test_SendAsync_WhenEmailIsDisabled_DoesNothing()
		{
			//Arrange
			var settings = TestData.Settings(emailEnabled: false);
			settings.EmailSmtpHost = "no-such-host.invalid";
			var emailNotifier = new EmailNotifier(settings);

			//Act

			//Assert
			Assert.DoesNotThrowAsync(async () => await emailNotifier.SendAsync("subject", "body"));
		}

		[Test]
		public void Test_SendAsync_WhenThereAreNoRecipients_DoesNothing()
		{
			//Arrange
			var settings = TestData.Settings();
			settings.EmailToAddresses = new List<string>();
			settings.EmailSmtpHost = "no-such-host.invalid";
			var emailNotifier = new EmailNotifier(settings);

			//Act

			//Assert
			Assert.DoesNotThrowAsync(async () => await emailNotifier.SendAsync("subject", "body"));
		}

		[Test]
		public void Test_SendAsync_WhenRecipientsAreNull_DoesNothing()
		{
			//Arrange
			var settings = TestData.Settings();
			settings.EmailToAddresses = null;
			var emailNotifier = new EmailNotifier(settings);

			//Act

			//Assert
			Assert.DoesNotThrowAsync(async () => await emailNotifier.SendAsync("subject", "body"));
		}
	}
}
