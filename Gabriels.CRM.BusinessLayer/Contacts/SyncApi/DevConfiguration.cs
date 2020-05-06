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
		private const string DevBasePath = "https://elasticapi.realplusonline.com";

		/// <summary>
		/// The initial token, from the dev environment.
		/// </summary>
		private const string DevToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy5taWNyb3NvZnQuY29tL3dzLzIwMDgvMDYvaWRlbnRpdHkvY2xhaW1zL3JvbGUiOiJjdXN0b21lci1hZG1pbiIsImNvbXBhbnlJZCI6IjE0ODQiLCJuYmYiOjE1ODI4MjAwNTYsImV4cCI6MTYxNDM1NjA1NiwiaXNzIjoicmVhbHBsdXMuY29yZWFwaSIsImF1ZCI6InJlYWxwbHVzLmNvcmVhcGkvZGVnaS1kZXYifQ.jbrpcdnFuPuH6TVg72VXqCi_8AC6w03aAaEQSZjppxI";

		/// <summary>
		/// Gets or sets the development environment API client for making HTTP calls.
		/// </summary>
		/// <value>The API client.</value>
		public static ApiClient DevApiClient = new ApiClient(DevBasePath, DevToken);
    }
}
