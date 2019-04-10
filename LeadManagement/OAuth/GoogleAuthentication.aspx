<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="GoogleAuthentication.aspx.cs" Inherits="LeadManagement.GoogleAuthentication" Async="true"%>
<%if(!String.IsNullOrEmpty(Status))
  {%>
  <script type="text/javascript">
    window.close();
  </script>
  <%}%>