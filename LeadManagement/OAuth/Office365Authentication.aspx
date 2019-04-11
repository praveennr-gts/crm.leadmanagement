<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Office365Authentication.aspx.cs" Inherits="LeadManagement.Office365Authentication" Async="true"%>
<%if(!String.IsNullOrEmpty(Status))
  {%>
  <script type="text/javascript">
    window.close();
  </script>
  <%}%>