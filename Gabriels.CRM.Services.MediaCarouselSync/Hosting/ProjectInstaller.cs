using System.ComponentModel;
using System.Configuration.Install;
using System.ServiceProcess;

namespace Gabriels.CRM.Services.MediaCarouselSync.Hosting
{
	/// <summary>
	/// Installer for InstallUtil.exe. Lets ops install/uninstall via:
	///   InstallUtil.exe Gabriels.CRM.Services.MediaCarouselSync.exe
	///   InstallUtil.exe /u Gabriels.CRM.Services.MediaCarouselSync.exe
	///
	/// Alternatively, sc.exe create works just as well.
	/// </summary>
	[RunInstaller(true)]
	public class ProjectInstaller : Installer
	{
		public ProjectInstaller()
		{
			var processInstaller = new ServiceProcessInstaller
			{
				// LocalSystem is broad; prefer a dedicated service account in production.
				// Override after install via services.msc → Log On tab.
				Account = ServiceAccount.LocalSystem
			};

			var serviceInstaller = new ServiceInstaller
			{
				ServiceName = MediaCarouselSyncService.Name,
				DisplayName = MediaCarouselSyncService.DisplayName,
				Description = "Daily ES → DB Media Carousel listing slides reconciliation.",
				StartType = ServiceStartMode.Automatic,
				DelayedAutoStart = true
			};

			Installers.Add(processInstaller);
			Installers.Add(serviceInstaller);
		}
	}
}
