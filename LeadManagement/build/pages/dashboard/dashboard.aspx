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

  <link href="../../stylesheets/application.css" media="screen" rel="stylesheet" type="text/css" />
    <link href="../../stylesheets/crm.css" media="screen" rel="stylesheet" type="text/css" />
  <script src="../../javascripts/application.js" type="text/javascript"></script>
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
          <span class="breadcrumb-label"><i class="icon-home"></i> Home</span>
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
     <h3 class="title">
            My Leads
          </h3>
        <ul class="myleads">
         <li>Name</li>   
             <li>Email</li> 
                 <li>Phone</li> 
                      <li>Last Active</li> 
                      <li>Status</li> 
                    <li>Contact Listings</li> 
                       <li>Saved Listings</li> 
                          <li>Saved Searches</li> 
                           <%foreach(Lead lead in leads)
                             {%> 
                           
                                 <li >
                                     <%=lead.Name%>
                                 </li>
                                 
                                 <li >
                                     <%=lead.Email%>
                                 </li>
                                 
                                 <li >
                                     <%=lead.Phone%>
                                 </li>
                                 
                                 <li>
                                     <%=lead.LastActive%>
                                 </li>
                                 <li>
                                     <%=lead.LeadStatus%>
                                 </li>
                                  <li>
                                     <%=lead.ContactListingsCount%>
                                 </li>
                                   <li>
                                     <%=lead.SavedListingsCount%>
                                 </li>
                                   <li>
                                     <%=lead.SavedSearchesCount%>
                                 </li>
                             
                             
                             <% }%>
                         
        </ul>

</div>

  </div>
</div>
  
</body>
