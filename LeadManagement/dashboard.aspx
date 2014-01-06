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
                <div id="dataTables">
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
    <div class="btn-group">
        <button class="btn btn-default"><i class="icon-cog"></i> Follow-Up</button>
        <button class="btn btn-default dropdown-toggle" data-toggle="dropdown"><span class="caret"></span></button>
        <ul class="dropdown-menu">
            <li><a href="#">Email Sent</a></li>
            <li><a href="#">Called</a></li>
            <li class="divider"></li>
            <li><a href="#">Reassign</a></li>
        </ul>
    </div>
</script>



            
<script type="text/javascript">
    function ProcessLead(action, idlead, idagent) {

        $("#modal-btn-submit").off();
        $("#modal-btn-submit").on("click", function () {
            //lets remove the idwebsite prefix from idagent
            var arrIdAgentParts = $('#drdAgents').val().split('-');
            var id = idagent;

            if (arrIdAgentParts.length > 3) {
                id = arrIdAgentParts[2] + "-" + arrIdAgentParts[3];
            }

            console.log(id);

            $.ajax({
                url: "Includes/ajax/leads.aspx",
                data: {
                    "action": 'Reassign',
                    "params": JSON.stringify(
                        {
                            'idlead': idlead,
                            'idagent': id
                        })
                },
                success: function () {
                    $("#modal-form").modal('hide');
                }
            });
        });
        
        switch(action) {
            case 'Reassign':
                {
                    console.log(idagent);
                    $('#drdAgents').val(idagent).trigger('chosen:updated');
                    $("#modal-form").modal('show');
                    break;
                }                
        }
       
        
}

$(document).ready(function () {
    var source = $("#action-template").html();
    var template = Handlebars.compile(source);
    //        var context = { actions: [{ action: "Follow-up" }, { action: "Reassign"}] };

    //        Handlebars.registerHelper('action', function () {
    //            return new Handlebars.SafeString("<a  href=javascript:ProcessLead('" + this.action + "')>" + this.action + "</a>");
    //        });
    var context;

    var oTable = $("#dataTables table").dataTable({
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
            context = { actions: [{ action: "Follow-up", idlead: aData.IdLead }, { action: "Reassign", idlead: aData.IdLead, idagent: aData.ContactIdAgent}] };
            $('td:eq(8)', nRow).html(template(context));
            if (aData[4] == null) { $('td:eq(4)', nRow).html('[unassigned]'); }
        }
    });

    //responsive table
    var resizeTables = function () {
        if ($(window).width() < 767) { hideCol(false); }
        else if ($(window).width() > 767) { hideCol(true); }
    };

    function hideCol(bool) {
        for (var i = 3; i < 9; i++) {
            oTable.fnSetColumnVis(i, bool);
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
}

</script> 
    
</asp:Content>
  
