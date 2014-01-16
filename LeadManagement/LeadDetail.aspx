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
                <a href="/dashboard.aspx"><span class="breadcrumb-label"><i class="icon-dashboard"></i> Leads</span></a>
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
        <div id="toolBar" class="col-md-6 action-nav-normal action-nav-line">
            <div class="row action-nav-row">
                <div class="col-sm-3 action-nav-button">
                    <a data-toggle="modal" href="#modal-edit">                      
                        <span>Edit Details</span>
                    </a>
                    <span class="triangle-button red"><i class="icon-pencil"></i></span>
                </div>
          
                <div class="col-sm-3 action-nav-button">
                    <a href="#">
                        <span>Log Activity</span>
                    </a>
                    <span class="triangle-button green"><i class="icon-table"></i></span>
                </div>
          
                <div class="col-sm-3 action-nav-button">
                    <a href="#">
                        <span>Reassign</span>
                    </a>
                    <span class="triangle-button blue"><i class="icon-hand-right"></i></span>
                </div>
          
                <div class="col-sm-3 action-nav-button">
                    <a href="#">
                        <span>Add Note</span>
                    </a>
                    <span class="triangle-button orange"><i class="icon-plus-sign"></i></span>
                </div>
            </div>
        </div>
    </div>
</div>

<div class="container" id="dataLead"></div><!--end container-->

<div id="modal-edit" class="modal fade">
    <div class="modal-dialog">
        <div class="modal-content">
            <div class="modal-header">
                <button type="button" class="close" data-dismiss="modal" aria-hidden="true">&times;</button>
                <h6 class="modal-title">User Details</h6>
            </div>

            <div class="modal-body">
                <form id="userDetails" class="fill-up">
                    <div class="row">
                        <div class="col-lg-6">
                            <div class="form-group">
                                <label>Name:</label>
                                <input type="text" placeholder="Your name" name="username" class="validate[required]" data-prompt-position="topLeft" data-errormessage-value-missing="Your name is required!" />
                            </div>
                        </div>
                        <div class="col-lg-6">
                            <div class="form-group">
                                <label>Email:</label>
                                <input type="email" placeholder="Your email" name="email" class="validate[required,custom[email]]" data-prompt-position="topLeft" data-errormessage-value-missing="Your email is required!" />   
                            </div>         
                        </div>
                    </div>

                    <div class="divider"><span></span></div>

                    <div class="row">
                        <div class="col-lg-6">
                            <div class="form-group">
                                <label>Phone:</label>
                                <input type="text" placeholder="Your phone number" />
                            </div>
                        </div>
                        <div class="col-lg-6">
                            <div class="form-group">
                                <label>Last Active:</label>
                                <div style="height:26px; line-height:26px;">12/24/2013</div>     
                            </div>                 
                        </div>
                    </div>

                    <div class="divider"><span></span></div>

                    <div class="row">
                        <div class="col-lg-6">
                            <div class="form-group">
                                <label>Status</label>
                                <select class="uniform" name="colors"><option value="default">Default</option></select>
                            </div>
                        </div>
                        <div class="col-lg-6">     
                            <div class="form-group">
                                <label>Lead Type</label>
                                <select class="uniform" name="colors"><option value="default">Default</option></select>
                            </div>          
                        </div>
                    </div>
                </form>
            </div>

            <div class="modal-footer">
                <button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
                <button type="button" class="btn btn-blue" id="btnSave">Save changes</button>
            </div>
        </div><!-- /.modal-content -->
    </div><!-- /.modal-dialog -->
</div><!-- /.modal -->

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
                                <th><div></div></th>
                                <th><div>Address</div></th>
                                <th><div>Message</div></th>
                            </tr>
                            </thead>
                            <tbody>
                                {{#each ContactListings}}
                                    <tr>
                                        <td><div>{{IdRecord}}</div></td>
                                        <td><div>{{#if PropertyThumbnail}}<img src="{{PropertyThumbnail}}" class="thumb" />{{/if}}</div></td>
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

        $("#btnSave").click(function () {
            if ($("#userDetails").validationEngine("validate")) {
                return false;
            } else {
                $("#userDetails").validationEngine("updatePromptsPosition");
            }
        });

        $('#modal-edit').on('hide.bs.modal', function (e) {
            $("#userDetails").validationEngine("hideAll");
        });

    });

</script>

</asp:Content>


