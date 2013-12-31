<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="dashboard.aspx.cs" Inherits="LeadManagement.dashboard" MasterPageFile="Site.Master" %>
<%@ MasterType virtualpath="~/Site.master" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="MainContent">

<div class="row">
    <div class="area-top clearfix">
    <div class="pull-left header">
        <h3 class="title">
        <i class="icon-dashboard"></i>
        Dashboard
        </h3>
        <h5>
        <span>
            Welcome <b><%=Master.curLoginUser.GetName() %></b><br/>
        </span>
        </h5>
    </div>

    <ul class="list-inline pull-right sparkline-box">

        <li class="sparkline-row">
        <h4 class="blue"><span>Total Leads</span>[COUNT]</h4>
        </li>
    </ul>
    </div>
</div>

<div class="padded">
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

<div class="row">
    <div class="col-md-12">
        <div class="box">
            <div class="box-header">
                <span class="title"> My Leads</span>
            </div>

            <div class="box-content">
                <div id="dataTables">
                    <table cellpadding="0" cellspacing="0" border="0" class="responsive">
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
                                <th style="width: 40px"></th>
                            </tr>
                        </thead>
                        <tbody></tbody>
                    </table>
                </div>
            </div>   
        </div>
    </div>
</div>

<script id="entry-template" type="text/x-handlebars-template">
    <div class="btn-group">
        <button class="btn btn-xs btn-default dropdown-toggle" data-toggle="dropdown"><i class="icon-cog"></i></button>
        <ul class="dropdown-menu">
            {{#each actions}}
            <li>{{action}}</li>
            {{/each}}
        </ul>
    </div>
</script>
            
<script type="text/javascript">
    // sample json data for testing
    var test = [
        { "LastActive": "12/23/2013", "LeadStatus": 0, "LeadType": 0, "IsRegistered": true, "ContactListingsCount": 2, "SavedListingsCount": 3, "SavedSearchesCount": 7, "SavedSearches": null, "SavedListings": null, "Valid": true, "IdLead": 73, "IdUser": 40255, "IdWebsite": 180, "IdAccount": 660, "IdAccountGroup": 10, "ContactIdAgent": "", "IdRecord": null, "RecordType": 0, "Email": "irinak@gabriels.net", "Name": "irina", "Phone": "Not Available", "Message": null, "Title": null, "RequestDateTime": null, "SEOUrl": null },
        { "LastActive": "12/23/2013", "LeadStatus": 0, "LeadType": 0, "IsRegistered": true, "ContactListingsCount": 2, "SavedListingsCount": 3, "SavedSearchesCount": 17, "SavedSearches": null, "SavedListings": null, "Valid": true, "IdLead": 89, "IdUser": 40266, "IdWebsite": 180, "IdAccount": 660, "IdAccountGroup": 100, "ContactIdAgent": "", "IdRecord": null, "RecordType": 0, "Email": "yan@gabriels.net", "Name": "yan", "Phone": "Not Available", "Message": null, "Title": null, "RequestDateTime": null, "SEOUrl": null },
        { "LastActive": "12/23/2013", "LeadStatus": 0, "LeadType": 0, "IsRegistered": true, "ContactListingsCount": 2, "SavedListingsCount": 3, "SavedSearchesCount": 177, "SavedSearches": null, "SavedListings": null, "Valid": true, "IdLead": 58, "IdUser": 40287, "IdWebsite": 180, "IdAccount": 660, "IdAccountGroup": 1005, "ContactIdAgent": "", "IdRecord": null, "RecordType": 0, "Email": "brian@gabriels.net", "Name": "brian", "Phone": "Not Available", "Message": null, "Title": null, "RequestDateTime": null, "SEOUrl": null }
        ];

        $(document).ready(function () {
            var source = $("#entry-template").html();
            var template = Handlebars.compile(source);
            var context = { actions: [{ action: "Follow-up" }, { action: "Reassign"}] };

            Handlebars.registerHelper('action', function () {
                return new Handlebars.SafeString("<a href='#'>" + this.action + "</a>");
            });

            var oTable = $("#dataTables table").dataTable({
                //"bServerSide": true,
                "bProcessing": true,
                //"sAjaxSource": "/Includes/ajax/leads.aspx",
                "aaData": test,
                "aoColumns": [
                    { "mData": "Name" },
                    { "mData": "Email" },
                    { "mData": "Phone" },
                    { "mData": "LastActive" },
                    { "mData": "LeadStatus" },
                    { "mData": "ContactListingsCount" },
                    { "mData": "SavedListingsCount" },
                    { "mData": "SavedSearchesCount" },
                    { "mData": null }
                ],
                            "aoColumnDefs": [
                    { "bSearchable": false, "aTargets": [1, 2, 3, 4, 5, 6, 7, 8] },
                    { "bSortable": false, "aTargets": [1, 2, 8] },
		            { "sClass": "center", "aTargets": [4, 5, 6, 7] }
	            ],
                "fnRowCallback": function (nRow, aData, iDisplayIndex, iDisplayIndexFull) {
                    $('td:eq(0)', nRow).html('<a href="detail.aspx?id=' + aData.IdUser + '">' + aData.Name + '</a>');
                    $('td:eq(8)', nRow).html(template(context));
                }
            });

        });


        //        $.ajax({
        //            url: "/Includes/ajax/leads.aspx",
        //            context: $("#dataTables .dTable tbody"),
        //            dataType: "json",
        //            success: function (data) {

        //                var oldTbody = $("#dataTables .dTable tbody"),
        //                    newTbody = oldTbody.clone(true);

        //                for (var i = 0; i < data.length; i++) {
        //                    var tr = document.createElement("tr"), txt = "";
        //                    txt += "<td><a href="detail.aspx?id=data[i].id">" + data[i].Name + "</a></td>" + "<td>" + data[i].Email + "</td>" + "<td>" + data[i].Phone + "</td>" + "<td>" + data[i].LastActive + "</td>" + "<td class='center'>" + data[i].LeadStatus + "</td>" + "<td class='center'>" + data[i].ContactListinsCount + "</td>" + "<td class='center'>" + data[i].SavedListingsCount + "</td>" + "<td class='center'>" + data[i].SavedSearchesCount + "</td>";
        //                    $(tr).append(txt);
        //                }
        //                newTbody.append(tr);
        //                oldTbody.replaceWith(newTbody);
        //            }
        //        });
        //        .done(function () {
        //            var dropdown = "<td><div class=\"btn-group\"><button class=\"btn btn-xs btn-default dropdown-toggle\" data-toggle=\"dropdown\"><i class=\"icon-cog\"></i></button><ul class=\"dropdown-menu\"><li><a href=\"#\">Follow-up</a></li><li><a href=\"#\">Reassign</a></li></ul></div></td>";
        //            this.find("tr").append(dropdown);
        //        });



        //        oTable.fnClearTable();
        //        for (var i = 0; i < data.length; i++) {
        //            oTable.fnAddData(tepl(data[i]));
        //        }




</script> 
    
</asp:Content>
  
