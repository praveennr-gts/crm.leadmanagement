using System;
using System.Data;

namespace Gabriels.CRM.LeadManagement
{
     public class AgentBlogWrapper
    {
        public int ProcessStatus { get; set; }
        public String AgentBlogUrl { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }
    public class AgentBlog
    {

        public int IdAppUser { get; set; }
        public string AuthenticationToken { get; set; }
        public string IdAgent { get; set; }
        public int ProcessStatus { get; set; }
        public String AgentBlogUrl { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

        public AgentBlog(DataRow Record)
        {
            IdAppUser = (Record.Table.Columns.Contains("IdAppUser")) ? Convert.ToInt32(Record["IdAppUser"]) : -1;
            IdAgent = (Record.Table.Columns.Contains("IdAgent")) ? Convert.ToString(Record["IdAgent"]) : "";
            AuthenticationToken = (Record.Table.Columns.Contains("AuthenticationToken")) ? Convert.ToString(Record["AuthenticationToken"]) : "";
            AgentBlogUrl = (Record.Table.Columns.Contains("AgentBlogUrl")) ? Convert.ToString(Record["AgentBlogUrl"]) : "";
            if(AgentBlogUrl != "")
            {
                ProcessStatus = 1;
            }
            else
            {
                ProcessStatus = -10;
            }
            Username = (Record.Table.Columns.Contains("Username")) ? Convert.ToString(Record["Username"]) : "";
            Password = (Record.Table.Columns.Contains("Password")) ? Convert.ToString(Record["Password"]) : "";
            
        }
        public AgentBlog(int Status, string Url = null, string User = null, string Pwd = null)
        {
            ProcessStatus = Status;
            AgentBlogUrl = Url;
            Username = User;
            Password = Pwd;
        }
        public AgentBlogWrapper ToAgentBlogWrapper()
        {
            AgentBlogWrapper aw = new AgentBlogWrapper();
            aw.ProcessStatus = ProcessStatus;
            aw.AgentBlogUrl = AgentBlogUrl;
            aw.Username = Username;
            aw.Password = Password;
            return aw;
        }
       

    }

    public class GenerateAgentStatusResponse
    {
        public bool Status { get; set; }
        public string Message { get; set; }
        public string TimeStamp { get; set; }
        public String WebsiteUrl { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }
}