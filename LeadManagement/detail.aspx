<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="detail.aspx.cs" Inherits="LeadManagement.detail" MasterPageFile="Site.Master" %>
<%@ MasterType virtualpath="~/Site.master" %>
<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="MainContent">

    <div class="row">

      <div class="area-top clearfix">
        <div class="pull-left header">
          <h3 class="title">
            <i class="icon-book"></i>
            Lead
          </h3>
        </div>
      </div>
    </div>


  <div class="container padded">
    <div class="row">

      <!-- Breadcrumb line -->

      <div id="breadcrumbs">
         
        <div class="breadcrumb-button blue">
           <a href="/home.aspx"><span class="breadcrumb-label"><i class="icon-home"></i>Home</span></a>
          <span class="breadcrumb-arrow"><span></span></span>
        </div>
      
        <div class="breadcrumb-button blue">
           <a href="/dashboard.aspx"><span class="breadcrumb-label"><i class="icon-dashboard"></i> Dashboard</span></a>
          <span class="breadcrumb-arrow"><span></span></span>
        </div>

        <div class="breadcrumb-button">
          <span class="breadcrumb-label">
            <i class="icon-book"></i> Lead
          </span>
          <span class="breadcrumb-arrow"><span></span></span>
        </div>
      </div>
    </div>
  </div>

  <div class="container">
    <div class="row">
     <div class="box">
  <div class="box-header">
    <span class="title">User Details</span>
  </div>
  <div class="box-content">
    <table class="table table-normal">

      <tbody>
      <tr>
        <td>Name</td>
        <td><b><%=userLead.Name %></b></td>
      </tr>

      <tr>
        <td>Email</td>
        <td><b><%=userLead.Email %></b></td>
      </tr>

      <tr>
        <td>Phone</td>
        <td><b><%=userLead.Phone %></b></td>
      </tr>

      <tr>
        <td>Last Active</td>
        <td><b><%=userLead.LastActive %></b></td>
      </tr>
      
      
      <tr>
        <td>Status</td>
        <td><b><%=userLead.LeadStatus %></b></td>
      </tr>
        <tr>
        <td>Lead Type</td>
        <td><b><%=userLead.LeadType %></b></td>
      </tr>

      </tbody>
    </table>
  </div>
  </div>
   <div class="box">
  <div class="box-header">
    <span class="title">User Contacted Listing</span>
    <ul class="box-toolbar">
      <li><span class="label label-green"><%=userLead.ContactListingsCount %> Listing</span></li>
    </ul>
  </div>
  <div class="box-content">
    <table class="table table-normal">

      <tbody>
      <tr >
        <td>Record ID</td>
        <td><b><%=userLead.IdRecord %></b></td>
      </tr>

      <tr >
        <td>Record Info</td>
        <td><b><%=userLead.Title %></b></td>
      </tr>

      <tr >
        <td>Record URL</td>
        <td><b><a href="<%=userLead.SEOUrl %>" target="_blank"><%=userLead.SEOUrl %></a></b></td>
      </tr>
      </tbody>
    </table>
  </div>
  
</div>

</div>
</div>

</asp:Content>


