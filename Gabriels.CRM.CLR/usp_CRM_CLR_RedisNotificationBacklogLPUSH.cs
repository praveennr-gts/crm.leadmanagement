using Microsoft.SqlServer.Server;
using System.IO;
using System.Net;
using System.Text;

public partial class StoredProcedures
{
    [Microsoft.SqlServer.Server.SqlProcedure]
    public static void usp_CRM_CLR_RedisNotificationBacklogLPUSH(int idClient, int idNotificationEmail, string fileServiceUrl)
    {
		WebRequest request = WebRequest.Create(fileServiceUrl + "/RedisNotificationBacklogLPUSH");
		request.Method = "POST";
		string postData = string.Format("idClient={0}&idNotificationEmail={1}", idClient, idNotificationEmail);
		byte[] byteArray = Encoding.UTF8.GetBytes(postData);
		request.ContentType = "application/x-www-form-urlencoded";
		request.ContentLength = byteArray.Length;
		Stream dataStream = request.GetRequestStream();
		dataStream.Write(byteArray, 0, byteArray.Length);
		dataStream.Close();
		
		WebResponse response = request.GetResponse();
		dataStream = response.GetResponseStream();
		StreamReader reader = new StreamReader(dataStream);
		string responseFromServer = reader.ReadToEnd();
		reader.Close();
		dataStream.Close();
		response.Close();

		SqlContext.Pipe.Send(responseFromServer);
	}
}
