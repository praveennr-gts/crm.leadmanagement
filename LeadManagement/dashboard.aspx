<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="dashboard.aspx.cs" Inherits="LeadManagement.build.pages.dashboard.dashboard" %>
<%@ Import Namespace="Gabriels.CRM.LeadManagement" %>

<!doctype html>
<html>
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, maximum-scale=1, initial-scale=1, user-scalable=0">

  <!-- Always force latest IE rendering engine or request Chrome Frame -->
  <meta content="IE=edge,chrome=1" http-equiv="X-UA-Compatible">

  <link rel="stylesheet" href="https://fonts.googleapis.com/css?family=Open+Sans:400,600,800">

  <!-- Use title if it's in the page YAML frontmatter -->
  <title>Core Admin Theme</title>

  <link href="Includes/stylesheets/application.css" media="screen" rel="stylesheet" type="text/css" />
    <link href="Includes/stylesheets/crm.css" media="screen" rel="stylesheet" type="text/css" />
  <script src="Includes/javascripts/application.js" type="text/javascript"></script>
</head>

<body>

<nav class="navbar navbar-default navbar-inverse navbar-static-top" role="navigation">
  <!-- Brand and toggle get grouped for better mobile display -->
  <div class="navbar-header">
    <a class="navbar-brand" href="#">Lead Management System</a>

    
  </div>

  
</nav>
  <div class="main-content">
  <div class="container">
    <div class="row">

      <div class="area-top clearfix">
        <div class="pull-left header">
          <h3 class="title">
            <i class="icon-dashboard"></i>
            Dashboard
          </h3>
          <h5>
            <span>
              Welcome <b><%=AgentName %></b><br/>
            </span>
          </h5>
        </div>

        <ul class="list-inline pull-right sparkline-box">

          <li class="sparkline-row">
            <h4 class="blue"><span>Total Leads</span>  <%=TotalLeads %></h4>
          </li>
        </ul>
      </div>
    </div>
  </div>

  <div class="container padded">
    <div class="row">

      <!-- Breadcrumb line -->

      <div id="breadcrumbs">
        <div class="breadcrumb-button blue">
            <a href="/home.aspx"><span class="breadcrumb-label"><i class="icon-home"></i> Home</span></a>
          <span class="breadcrumb-arrow"><span></span></span>
        </div>

        

        <div class="breadcrumb-button">
          <span class="breadcrumb-label">
            <i class="icon-dashboard"></i> Dashboard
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
             <span class="title"> My Leads</span>
             <div class="box-content">
                 <div id="dataTables">
                <table cellpadding="0" cellspacing="0" border="0" class="dTable responsive">
                <thead>
                <tr>
                  <th><div>Name</div></th>
                  <th><div>Email</div></th>
                  <th><div>Phone</div></th>
                  <th><div>Last Active</div></th>
                  <th><div>Status</div></th>
                    <th><div>Contact Listings</div></th>
                      <th><div>Saved Listings</div></th>
                        <th><div>Saved Searches</div></th>
                </tr>
                </thead>
                <tbody>
                  <%foreach(Lead lead in leads)
                      {%> 
                            <tr>
                                <td>
                                    <a href="/detail.aspx?id=<%=lead.IdLead %>"> <%=lead.Name%></a>
                                   
                                </td>
                                 
                                <td >
                                    <%=lead.Email%>
                                </td>
                                 
                                <td >
                                    <%=lead.Phone%>
                                </td>
                                 
                                <td>
                                    <%=lead.LastActive%>
                                </td>
                                <td>
                                    <%=lead.LeadStatus%>
                                </td>
                                <td>
                                    <%=lead.ContactListingsCount%>
                                </td>
                                <td>
                                    <%=lead.SavedListingsCount%>
                                </td>
                                <td class="center">
                                    <%=lead.SavedSearchesCount%>
                                </td>
                             
                            </tr>   
                         <% }%>
                </tbody>
                </table>
                </div>
                     </div>
                         </div>   
                        </div>
                </div>

                  </div>
                </div>
  
</body>
