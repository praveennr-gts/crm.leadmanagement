using System.Threading.Tasks;

namespace Gabriels.CRM.Services.MediaCarouselSync.Notifications
{
	/// <summary>
	/// Sends operational e-mail. Only used for run failures, anomalies and safety guard aborts.
	/// </summary>
	public interface IEmailNotifier
	{
		Task SendAsync(string subject, string body);
	}
}
