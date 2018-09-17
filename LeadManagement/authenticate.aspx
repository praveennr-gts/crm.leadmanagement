<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Authenticate.aspx.cs" Inherits="LeadManagement.authenticate" Async="true"%>
<%if(!String.IsNullOrEmpty(Status))
  {%>
  <script type="text/javascript">
    window.close();
  </script>
  <%}%>