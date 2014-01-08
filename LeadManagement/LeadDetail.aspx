<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LeadDetail.aspx.cs" Inherits="LeadManagement.LeadDetail" MasterPageFile="Site.Master" %>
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

    <div class="container" id="dataLead"></div><!--end container-->
    <script  id="lead-template" type="text/x-handlebars-template">
         <div class="row">
          <!--User Info -->
          <div class="box">
              <div class="box-header">
                <span class="title">User Details</span>
              </div>
              <div class="box-content">
                 <div id="detailLead">
                    <table cellpadding="0" cellspacing="0" border="0">
                        <thead>
                            <tr>
                                <th><div>Name</div></th>                                
                                <th><div>Email</div></th>                                
                                <th><div>Phone</div></th> 
                                <th><div>Message</div></th>                                     
                                <th><div>Last Active</div></th>                                
                                <th><div>Status</div></th>                                
                                <th><div>Lead Type</div></th>                                            
                            </tr>
                            <tr>                               
                                <td><div>{{Name}}</div></td>                               
                                <td><div>{{Email}}</div></td>                                
                                <td><div>{{Phone}}</div></td>
                                <td><div>{{Message}}</div></td>                                
                                <td><div>{{LastActive}}</div></td>                                
                                <td><div>{{LeadStatus}}</div></td>                                
                                <td><div>{{LeadType}}</div></td>                               
                            </tr>
                        </thead>
                        <tbody></tbody>
                    </table>
                </div>
              </div>
        </div>
  
          <!--Activity History -->
          <div class="box">
              <div class="box-header">
                <span class="title">Activity History</span>
              </div>
              <div class="box-content">
                   <div id="activityHistory">
                        <table class="table table-normal">
                            <thead>
                                        <tr>
                                            <th><div>Activity Type</div></th>                                           
                                            <th><div>Id Record</div></th>
                                            <th><div>Date Created</div></th>
                                            <th><div>Comments</div></th>
                                        </tr>
                                        {{#each Activities}}
                                        <tr>
                                            <td><div>{{DisplayType}}</div></td>                                           
                                            <td><div>{{IdRecord}}</div></td>
                                            <td><div>{{DateCreated}}</div></td>
                                            <td><div>{{Comments}}</div></td>
                                        </tr>
                                        {{/each}}
                             </thead>
                             <tbody></tbody>
                        </table>    
                     </div>
                </div>  
            </div>

          <!--Contacted listings -->
          <div class="box">
              <div class="box-header">
                <span class="title">User Contacted Listing</span>
                <ul class="box-toolbar">
                  <li><span class="label label-green">Contacted  {{ContactedListingsCount}} Listings</span></li>
                </ul>
              </div>
              <div class="box-content">
                   <div id="contactListings">
                        <table class="table table-normal">
                            <thead>
                                        <tr>
                                            <th><div>Record ID</div></th>
                                            <th><div>Record Info</div></th>
                                            <th><div>Record URL</div></th>
                                        </tr>
                                        <tr>
                                            <td><div>{{IdRecord}}</div></td>
                                            <td><div>{{RecordTitle}}</div></td>
                                            <td><div>{{SEOUrl}}</div></td>
                                        </tr>
                             </thead>
                             <tbody></tbody>
                        </table>    
                     </div>
                </div>  
            </div>
      
          <!--Saved listings -->
          <div class="box">
          <div class="box-header">
            <span class="title">User Saved Listings</span>
            <ul class="box-toolbar">
              <li><span class="label label-green">{{SavedListingsCount}}</span></li>
            </ul>
          </div>
          <div class="box-content">
               <div id="savedListings">
                    <table class="table table-normal">
                        <thead>
                                    <tr>
                                        <th><div>Section</div></th>
                                        <th><div>Listing Info</div></th>
                                        <th><div>Listing URL</div></th>
                                        <th><div>Searched Location</div></th>
                                        <th><div>Date Saved</div></th>
                                        <th><div>Alert</div></th>
                                    </tr>
                                    {{#each SavedListings}}
                                    <tr>
                                        <th><div>{{Channel}}</div></th>
                                        <th><div>{{Title}}</div></th>
                                        <th><div>{{SeoURL}}</div></th>
                                        <th><div>{{SearchLocation}}</div></th>
                                        <th><div>{{DateCreated}}</div></th>
                                        <th><div>{{IsAlert}}</div></th>
                                    </tr>
                                    {{/each}}
                         </thead>
                         <tbody></tbody>
                    </table>    
                 </div>
            </div>
        </div>

          <!--Saved Searches -->
          <div class="box">
          <div class="box-header">
            <span class="title">User Saved Searches</span>
            <ul class="box-toolbar">
              <li><span class="label label-green">{{SavedSearchesCount}}</span></li>
            </ul>
          </div>
          <div class="box-content">
               <div id="savedSearches">
                    <table class="table table-normal">
                        <thead>
                                   <tr>
                                        <th><div>Section</div></th>
                                        <th><div>Search Title</div></th>
                                        <th><div>Search URL</div></th>
                                        <th><div>Search Location</div></th>
                                        <th><div>Date Saved</div></th>
                                        <th><div>Alert</div></th>
                                    </tr>
                                    {{#each SavedSearches}}
                                     <tr>
                                        <th><div>{{Channel}}</div></th>
                                        <th><div>{{Title}}</div></th>
                                        <th><div>{{SeoURL}}</div></th>
                                        <th><div>{{DateCreated}}</div></th>
                                        <th><div>{{IsAlert}}</div></th>
                                    </tr>
                                    {{/each}}
                         </thead>
                         <tbody></tbody>
                    </table>    
                 </div>
            </div>
        </div>
        </div><!--end row-->

    </script>
    
    <script type = "text/javascript">
        $(document).ready(function () {
            var IdLead = <%=IdLead %>
            var leadSource = $("#lead-template").html();
            var leadTemplate = Handlebars.compile(leadSource);
            var leadContext;
            //we will grab the data  from ajax call - build the context and process the template; once done append the result to 
            //container 
            $.ajax({
                url: "Includes/ajax/leads.aspx",
                data: {
                    "action": 'Detail',
                    "params": JSON.stringify(
                        {
                            'idlead': <%=IdLead %>
                        })
                },
                success: function (LeadData) {
                    //leadContext = eval(LeadData);
                    leadContext= jQuery.parseJSON(LeadData);
                    //REALLY - http://rayfd.me/2007/03/28/why-wont-eval-eval-my-json-or-json-object-object-literal/
                    //CANNOT BELIEVE IT !!!
                    
                    if(leadContext.Valid) {                        
                         $("#dataLead").html(leadTemplate(leadContext));
                    }
                    else {
                        $("#dataLead").html("Invalid Lead");
                    }
                }
            });

        });
    </script>

</asp:Content>


