namespace Gabriels.CRM.BusinessLayer.Contacts.SyncApi
{
	/// <summary>
	/// Represents a set of configuration settings
	/// </summary>
	public partial class Configuration
	{
		/// <summary>
		/// The initial base path, from the dev environment.
		/// </summary>
		private const string ProdBasePath = "https://api.realplusonline.com";

		/// <summary>
		/// The initial token, from the dev environment.
		/// </summary>
		private const string ProdToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy5taWNyb3NvZnQuY29tL3dzLzIwMDgvMDYvaWRlbnRpdHkvY2xhaW1zL3JvbGUiOiJjdXN0b21lci1hZG1pbiIsImNvbXBhbnlJZCI6IjE0ODQiLCJuYmYiOjE1ODc5ODM0NjQsImV4cCI6NDcxMDA0NzQ2NCwiaXNzIjoicmVhbHBsdXMuY29yZWFwaSIsImF1ZCI6InJlYWxwbHVzLmNvcmVhcGkvZGVnaS1wcm9kIn0.lHPCV9Z6lrSvQhczYvxOgZaqeCuogvlJXVnFwanF_e8";

		/// <summary>
		/// Gets or sets the development environment API client for making HTTP calls.
		/// </summary>
		/// <value>The API client.</value>
		public static ApiClient ProdApiClient = new ApiClient(ProdBasePath, ProdToken);
	}
}