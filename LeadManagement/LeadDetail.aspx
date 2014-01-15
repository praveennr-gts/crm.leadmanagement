<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LeadDetail.aspx.cs" Inherits="LeadManagement.LeadDetail" MasterPageFile="Site.Master" %>
<%@ MasterType virtualpath="~/Site.master" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="MainContent">

<div class="container">
    <div class="row">
      <div class="area-top clearfix">
        <div class="pull-left header">
          <h3 class="title"><i class="icon-book"></i>Lead</h3>
        </div>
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
        <div class="col-md-7">
            <div class="row">
                <div class="col-md-3">
                    <div class="well relative">
                    <span class="triangle-button red"><i class="icon-pencil"></i></span>
                    Edit Details
                    </div>
                </div>
          
                <div class="col-md-3">
                    <div class="well relative">
                    <span class="triangle-button green"><i class="icon-table"></i></span>
                    Log Activity
                    </div>
                </div>
          
                <div class="col-md-3">
                    <div class="well relative">
                    <span class="triangle-button blue"><i class="icon-hand-right"></i></span>
                    Reassign
                    </div>
                </div>
          
                <div class="col-md-3">
                    <div class="well relative">
                    <span class="triangle-button orange"><i class="icon-plus-sign"></i></span>
                    Add Note
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>

<div class="container" id="dataLead"></div><!--end container-->

    <script  id="lead-template" type="text/x-handlebars-template">
          <!--User Info -->
          <div class="box">
              <div class="box-header">
                <span class="title">User Details</span>
              </div>
              <div class="box-content">
                 <div id="detailLead">
                    <table cellpadding="0" cellspacing="0" border="0" class="dataTable">
                        <tbody>
                            <tr>
                                <td><div>Name</div></td>
                                <td><div>{{Name}}</div></td>
                            </tr>
                            <tr>
                                <td><div>Email</div></td>
                                <td><div>{{Email}}</div></td>
                            </tr>
                            <tr>
                                <td><div>Phone</div></td>
                                <td><div>{{Phone}}</div></td>
                            </tr>
                            <tr>
                                <td><div>Last Active</div></td>
                                <td><div>{{LastActive}}</div></td>
                            </tr>
                            <tr>
                                <td><div>Status</div></td>
                                <td><div>{{LeadStatus}}</div></td>
                            </tr>
                            <tr>
                                <td><div>Lead Type</div></td>
                                <td><div>{{LeadType}}</div></td>
                            </tr>
                        </tbody>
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
                        <table class="dataTable table-normal">
                            <thead>
                                <tr>
                                    <th><div>Activity Type</div></th>                                           
                                    <th><div>Id Record</div></th>
                                    <th><div>Date Created</div></th>
                                    <th><div>Comments</div></th>
                                </tr>
                             </thead>
                             <tbody>
                                {{#each Activities}}
                                    <tr>
                                        <td><div>{{DisplayType}}</div></td>                                           
                                        <td><div>{{IdRecord}}</div></td>
                                        <td><div>{{DateCreated}}</div></td>
                                        <td><div>{{Comments}}</div></td>
                                    </tr>
                                {{/each}}
                             </tbody>
                        </table>    
                     </div>
                </div>  
            </div>

          <!--Contacted listings -->
          <div class="box">
              <div class="box-header">
                <span class="title">User Contacted Listings</span>
                <ul class="box-toolbar">
                  <li><span class="label label-green">{{ContactListingsCount}}</span></li>
                </ul>
              </div>
              <div class="box-content">
                   <div id="contactListings">
                        <table class="dataTable table-normal">
                            <thead>
                                <tr>
                                    <th><div></div></th>
                                    <th><div>Address</div></th>
                                    <th><div>Message</div></th>
                                </tr>
                             </thead>
                             <tbody>
                                    {{#each ContactListings}}
                                        <tr>
                                            <td><div>{{IdRecord}}</div></td>
                                            <td><div><a href="{{SEOUrl}}" target="_blank" style="color:#1c66c7; text-decoration:underline;">{{Title}}</a></div></td>
                                            <td><div>{{Message}}</div></td>
                                        </tr>
                                    {{/each}}                            
                             </tbody>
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
                    <table class="dataTable table-normal">
                        <thead>
                            <tr>
                                <th><div>Section</div></th>
                                <th><div>Listing Info</div></th>
                                <th><div>Listing URL</div></th>
                                <th><div>Searched Location</div></th>
                                <th><div>Date Saved</div></th>
                                <th><div>Alert</div></th>
                            </tr>
                         </thead>
                         <tbody>
                            {{#each SavedListings}}
                                <tr>
                                    <td><div>{{Channel}}</div></td>
                                    <td><div>{{Title}}</div></td>
                                    <td><div>{{SeoURL}}</div></td>
                                    <td><div>{{SearchLocation}}</div></td>
                                    <td><div>{{DateCreated}}</div></td>
                                    <td><div>{{IsAlert}}</div></td>
                                </tr>
                            {{/each}}
                         </tbody>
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
                    <table class="dataTable table-normal">
                        <thead>
                            <tr>
                                <th><div>Section</div></th>
                                <th><div>Search Title</div></th>
                                <th><div>Search URL</div></th>
                                <th><div>Search Location</div></th>
                                <th><div>Date Saved</div></th>
                                <th><div>Alert</div></th>
                            </tr>
                         </thead>
                         <tbody>
                            {{#each SavedSearches}}
                                <tr>
                                    <th><div>{{Channel}}</div></th>
                                    <th><div>{{Title}}</div></th>
                                    <th><div>{{SeoURL}}</div></th>
                                    <th><div>{{DateCreated}}</div></th>
                                    <th><div>{{IsAlert}}</div></th>
                                </tr>
                            {{/each}}                    
                         </tbody>
                    </table>    
                 </div>
            </div>
        </div>

    </script>
    
    <script type = "text/javascript">

        $(document).ready(function () {         
            var idLead = <%=IdLead %>;          
            var leadSource = $("#lead-template").html();
            var leadTemplate = Handlebars.compile(leadSource);
            var leadContext;

            $.ajax({
                url: "Includes/ajax/leads.aspx",
                data: {
                    "action": 'Detail',
                    "params": JSON.stringify(
                        {
                            'idlead': idLead
                        })
                },
                success: function (leadData) {
                    leadContext= jQuery.parseJSON(leadData);
                   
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


