using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;

namespace ListingsService
{
	[ServiceContract]
	public interface IListingsService
	{
		[OperationContract(Name = "GetListings"), WebInvoke(Method = "GET", RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json,
			UriTemplate = "/getlistings?idAccountGroup={idAccountGroup}&idWebsite={idWebsite}&searchType={searchType}&idListings={idListings}&idMLS={idMLS}&zip={zip}&recordAttributes={recordAttributes}&token={token}")]
		ProcessResult GetListings(int idAccountGroup, int idWebsite, int searchType, string idListings, string idMLS, string zip, string recordAttributes, string token);
	}

	[DataContract]
	public class ProcessResult
	{
		public object Data { get; set; }
		public string Message { get; set; }
		public bool Success { get; set; }
	}
}
