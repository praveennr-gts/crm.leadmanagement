using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[assembly: AssemblyTitle("Gabriels.CRM.Services.MediaCarouselSync")]
[assembly: AssemblyDescription("Daily ES → DB Media Carousel listing slides reconciliation service.")]
[assembly: AssemblyCompany("Gabriels")]
[assembly: AssemblyProduct("Gabriels.CRM")]
[assembly: AssemblyCopyright("Copyright © Gabriels")]

[assembly: ComVisible(false)]
[assembly: Guid("6D1B7A1F-5C2D-4F00-9B12-3F4A2B6D7E80")]

// Lets the test project reach internal members - DailyScheduler.ComputeNextRun and the
// SyncServiceSettings setters. Nothing else is exposed.
[assembly: InternalsVisibleTo("Gabriels.CRM.Services.MediaCarouselSync.Tests")]

[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]
