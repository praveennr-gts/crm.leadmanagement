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
        <h4 class="blue"><span>Total Leads</span>COUNT</h4>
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
                <div id="myLeads">
                    <table cellpadding="0" cellspacing="0" border="0">
                        <thead>
                            <tr>
                                <th><div>Name</div></th>
                                <th><div>Email</div></th>
                                <th><div>Phone</div></th>
                                <th><div>Last Active</div></th>
                                <th><div>Agent Name</div></th>
                                <th><div>Contact Listings</div></th>
                                <th><div>Saved Listings</div></th>
                                <th><div>Saved Searches</div></th>
                                <th style="width: 148px"></th>
                            </tr>
                        </thead>
                        <tbody></tbody>
                    </table>
                </div>
            </div>   
        </div>

        <div class="box">
            <div class="box-header">
                <span class="title"> My Listings</span>
            </div>

            <div class="box-content">
                <div id="myListings">
                    <table cellpadding="0" cellspacing="0" border="0">
                        <thead>
                            <tr>
                                <th style="width: 40px"></th>
                                <th><div>Listing Id</div></th>
                                <th><div>Thumbnail</div></th>
                                <th><div>Address</div></th>
                                <th><div>Zip Code</div></th>
                            </tr>
                        </thead>
                        <tbody></tbody>
                    </table>
                </div>
            </div>   
        </div>

    </div>
</div>

<div id="modal-form" class="modal fade">&nbsp;</div>

<script  id="modal-template" type="text/x-handlebars-template">
  <div class="modal-dialog">
    <div class="modal-content">
      <div class="modal-header">
        <button type="button" class="close" data-dismiss="modal" aria-hidden="true">&times;</button>
        <h6 id="modal-formLabel">Reassign Lead</h6>
      </div>
      <div class="modal-body">
        <form class="form-horizontal fill-up separate-sections" >
          <div id="agents">
            <label>Agent</label>
             <select class="chzn-select" id="drdAgents" name="Agents" >
              {{#each agents}}
                <option value="{{Key}}">{{Value}}</li>
              {{/each}}    
             </select>
          </div>
          <div class="divider"><span></span></div>
          <input type="hidden" id="idlead"/>
        </form>
      </div>
      <div class="modal-footer">
        <button class="btn btn-default" data-dismiss="modal">Cancel</button>
        <button class="btn btn-blue" id="modal-btn-submit">Reassign</button>
      </div>
    </div>
  </div>
</script>

<script id="action-template" type="text/x-handlebars-template">
    {{#each row}}
    <div class="btn-group" data-idagent='{{idagent}}' data-idlead={{idlead}}>
        <button class="btn btn-default"><i class="icon-cog"></i> Follow-Up</button>
        <button class="btn btn-default dropdown-toggle" data-toggle="dropdown"><span class="caret"></span></button>
        <ul class="dropdown-menu">
            <li><a href="javascript:void(0)">Email Sent</a></li>
            <li><a href="javascript:void(0)">Called</a></li>
            <li class="divider"></li>
            <li><a class="btn-reassign" href="javascript:void(0)">Reassign</a></li>
        </ul>
    </div>
    {{/each}}
</script>



            
<script type="text/javascript">

    var myLeads, myListings;

    $(document).ready(function () {
        var source = $("#action-template").html();
        var template = Handlebars.compile(source);
        var context;

        myLeads = $("#myLeads table").dataTable({
            "bJQueryUI": false,
            "bAutoWidth": false,
            "bLengthChange": false,
            "sPaginationType": "full_numbers",
            "sDom": "<\"table-header\"fl>t<\"table-footer\"ip>",
            "bServerSide": false,
            "sAjaxSource": "/Includes/ajax/leads.aspx",
            "fnServerData": function (sSource, aoData, fnCallback) {
                $.getJSON(sSource, aoData, function (json) {
                    map = {};
                    map["aaData"] = json;
                    fnCallback(map);
                    $(".area-top .sparkline-box h4.blue").contents().last()[0].textContent = json.length;
                })
            },
            "aoColumns": [
                { "mData": "Name" },
                { "mData": "Email" },
                { "mData": "Phone" },
                { "mData": "LastActive" },
                { "mData": "ContactNameAgent" },
                { "mData": "ContactListingsCount" },
                { "mData": "SavedListingsCount" },
                { "mData": "SavedSearchesCount" },
                { "mData": null }
            ],
            "aoColumnDefs": [
                { "bSearchable": false, "aTargets": [1, 2, 3, 4, 5, 6, 7, 8] },
                { "bSortable": false, "aTargets": [1, 2, 8] },
                { "sClass": "center", "aTargets": [5, 6, 7] }
            ],
            "fnRowCallback": function (nRow, aData, iDisplayIndex, iDisplayIndexFull) {
                $('td:eq(0)', nRow).html('<a href="detail.aspx?id=' + aData.IdUser + '">' + aData.Name + '</a>');
                if ($('td', nRow).length == 9) {
                    context = { row: [{ idlead: aData.IdLead, idagent: aData.ContactIdAgent}] };
                    $('td:eq(8)', nRow).html(template(context));
                    if (aData.ContactNameAgent == null) { $('td:eq(4)', nRow).html('[unassigned]'); }
                }
            }
        });

        myListings = $("#myListings table").dataTable({
            "bJQueryUI": false,
            "bAutoWidth": false,
            "bLengthChange": false,
            "sPaginationType": "full_numbers",
            "sDom": "<\"table-header\"fl>t<\"table-footer\"ip>",
            "bServerSide": false,
            "sAjaxSource": "/Includes/ajax/listings.aspx",
            "fnServerData": function (sSource, aoData, fnCallback) {
                $.getJSON(sSource, aoData, function (json) {
                    map = {};
                    map["aaData"] = json;
                    fnCallback(map);
                })
            },
            "aoColumns": [
                { "mData": null },
                { "mData": "IdListing", "sWidth": "150px" },
                { "mData": "PropertyThumbnail", "sWidth": "84px" },
                { "mData": "Address" },
                { "mData": "AddrZip", "sWidth": "100px" }
            ],
            "aoColumnDefs": [
                { "bSearchable": false, "aTargets": [0, 2, 3, 4] },
                { "bSortable": false, "aTargets": [0, 2, 3] },
                { "sClass": "center", "aTargets": [2] }
            ],
            "fnRowCallback": function (nRow, aData, iDisplayIndex, iDisplayIndexFull) {
                $('td:eq(0)', nRow).html('<input type="checkbox" class="icheck" id="' + aData.IdListing + '">');
                if ($('td', nRow).length == 3) {
                    $('td:eq(2)', nRow).html('<a href="' + aData.SeoURL + '" target="_blank">' + aData.Address + '</a>');
                } else {
                    $('td:eq(2)', nRow).html('<img src="' + aData.PropertyThumbnail + '" class="thumb">');
                    $('td:eq(3)', nRow).html('<a href="' + aData.SeoURL + '" target="_blank">' + aData.Address + '</a>');
                    $('td:eq(4)', nRow).html(aData.AddrZip);
                }
            }
        });

        //responsive table
        var resizeTables = function () {
            if ($(window).width() < 767) {
                setCol(myLeads, [3, 4, 5, 6, 7, 8], false);
                setCol(myListings, [2, 4], false);
            }
            else if ($(window).width() > 767) {
                setCol(myLeads, [3, 4, 5, 6, 7, 8], true);
                setCol(myListings, [2, 4], true);
            }
        };

        function setCol(oTable, arr, bool) {
            for (var i = 0; i < arr.length; i++) {
                oTable.fnSetColumnVis(arr[i], bool);
            }
        }

        $(window).load(resizeTables);
        $(window).bind("resize", resizeTables);

        //Initialize Reassign Modal Template
        initReassignTemplate();
    });

    function initReassignTemplate() {
        var source = $("#modal-template").html();
        var template = Handlebars.compile(source);

        $.ajax({
            type: "POST",
            url: "Includes/ajax/agent.aspx",
            success: function (response, textStatus, jqXHR) {
                var context = { agents: eval(response) };
                $("#modal-form").html(template(context));
                $(".chzn-select").select2();
            }
        });

        $("#myLeads").on("click", ".btn-reassign", function () {
            var idagent = $(this).closest(".btn-group").data("idagent");
            var idlead = $(this).closest(".btn-group").data("idlead");
            
            ProcessLead(idlead, idagent);
        });
    }

    function ProcessLead(idlead, idagent) {
       $("#modal-btn-submit").off();
        $("#modal-btn-submit").on("click", function () {
            //lets remove the idwebsite prefix from idagent
            $.ajax({
                url: "Includes/ajax/leads.aspx",
                data: {
                    "action": 'Reassign',
                    "params": JSON.stringify(
                        {
                            'idlead': idlead,
                            'idagent': $("#drdAgents").val()
                        })
                },
                success: function () {
                    myLeads.fnReloadAjax();
                    $("#modal-form").modal('hide');
                }
            });
        });

      
        $("#drdAgents").select2("val", idagent);
        $("#modal-form").modal('show');

    }






</script> 
    
</asp:Content>
  
