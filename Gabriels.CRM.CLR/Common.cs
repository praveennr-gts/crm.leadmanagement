using Microsoft.SqlServer.Server;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;

public partial class StoredProcedures
{
	public static void PerformRequestAndWaitForResponse(string url, string postData)
	{
		ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, errors) => true;

		HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
		request.Method = "POST";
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



