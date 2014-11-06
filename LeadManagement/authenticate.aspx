<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="authenticate.aspx.cs" Inherits="LeadManagement.authenticate" %>
<%if(!String.IsNullOrEmpty(Status))
  {%>
  <script type="text/javascript">
    window.close();
  </script>
  <%}%>