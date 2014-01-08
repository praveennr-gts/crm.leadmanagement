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
                                <th><div>Info</div></th>
                                <th></th>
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
                                <th></th>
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

<script  id="modal-reassign-template" type="text/x-handlebars-template">
  <div id="modal-reassign-form" class="modal fade">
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
        </form>
      </div>
      <div class="modal-footer">
        <button class="btn btn-default" data-dismiss="modal">Cancel</button>
        <button class="btn btn-blue" id="modal-btn-submit">Reassign</button>
      </div>
    </div>
  </div>
  </div>
</script>

<script id="modal-activity-template" type="text/x-handlebars-template">
    <div id="modal-activity-form" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-hidden="true">&times;</button>
                    <h6 id="modal-formLabel">New Lead Activity</h6>
                </div>
                <div class="modal-body">
                    <form class="form-horizontal fill-up separate-sections" >
                            <label>Activity Type</label>
                            <select id="activityType">
                                <option value="-1">--Select Activity--</option>
                                <option value="10">Email Sent</option>
                                <option value="20">Called</option>
                            </select>         
                            <div class="divider"></div>                   
                            <label>Comments</label>
                            <textarea rows="6" id="txtComments"/>
                    </form>
                </div>
                <div class="modal-footer">
                    <button class="btn btn-default" data-dismiss="modal">Cancel</button>
                    <button class="btn btn-blue" id="modal-btn-activity">Submit</button>
                </div>
            </div>
        </div>
    </div>
</script>

<script id="action-template" type="text/x-handlebars-template">
    {{#each row}}
    <div class="btn-group" data-idagent='{{idagent}}' data-idlead={{idlead}}>
        <button class="btn btn-default dropdown-default"><i class="icon-cog"></i> Follow-Up</button>
        <button class="btn btn-default dropdown-toggle" data-toggle="dropdown"><span class="caret"></span></button>
        <ul class="dropdown-menu">
            <li><a href="javascript:void(0)" class="btn-emailsent">Email Sent</a></li>
            <li><a href="javascript:void(0)" class="btn-called">Called</a></li>
            <li class="divider"></li>
            <li><a class="btn-reassign" href="javascript:void(0)">Reassign</a></li>
        </ul>
    </div>
    {{/each}}
</script>

<script id="info-template" type="text/x-handlebars-template">
    <ul class="action-nav-normal">
        <li class="action-nav-button">
            <a href="#" class="tip" title="Contact Listings">
                <span class="icon-stack">
                    <i class="icon-home icon-stack-base"></i>
                    <i class="icon-share icon-stack-top"></i>
                </span>
            </a>
            <span class="label">{{ContactListingsCount}}</span>
        </li>
        <li class="action-nav-button">
            <a href="#" class="tip" title="Saved Listings">
                <span class="icon-stack">
                    <i class="icon-home icon-stack-base"></i>
                    <i class="icon-save icon-stack-top"></i>
                </span>
            </a>
            <span class="label">{{SavedListingsCount}}</span>
        </li>
        <li class="action-nav-button">
            <a href="#" class="tip" title="Saved Searches">
                <span class="icon-stack">
                    <i class="icon-search icon-stack-base"></i>
                    <i class="icon-save icon-stack-top"></i>
                </span>            
            </a>
            <span class="label">{{SavedSearchesCount}}</span>
        </li>
    </ul>
</script>

            
<script type="text/javascript">

    var myLeads, myListings;

    $(document).ready(function () {
        var infoSource = $("#info-template").html();
        var infoTemplate = Handlebars.compile(infoSource);
        var actionSource = $("#action-template").html();
        var actionTemplate = Handlebars.compile(actionSource);
        var actionContext, infoContext;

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
                { "mData": null },
                { "mData": null, "sWidth": "146px" }
            ],
            "aoColumnDefs": [
                { "bSearchable": false, "aTargets": [1, 2, 3, 4, 5, 6] },
                { "bSortable": false, "aTargets": [1, 2, 5, 6] },
                { "sClass": "center", "aTargets": [5, 6] }
            ],
            "fnRowCallback": function (nRow, aData, iDisplayIndex, iDisplayIndexFull) {
                $('td:eq(0)', nRow).html('<a href="detail.aspx?id=' + aData.IdUser + '">' + aData.Name + '</a>');
                if ($('td', nRow).length == 7) {
                    if (aData.ContactNameAgent == null) { $('td:eq(4)', nRow).html('[unassigned]'); }

                    infoContext = { ContactListingsCount: aData.ContactListingsCount, SavedListingsCount: aData.SavedListingsCount, SavedSearchesCount: aData.SavedSearchesCount };
                    $('td:eq(5)', nRow).html(infoTemplate(infoContext));
                    $('td:eq(5)', nRow).find('.tip').tooltip();

                    actionContext = { row: [{ idlead: aData.IdLead, idagent: aData.ContactIdAgent}] };
                    $('td:eq(6)', nRow).html(actionTemplate(actionContext));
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
                { "mData": null, "sWidth": "40px" },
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
        var checkRes = true;
        var resizeTables = function () {
            if ($(window).width() < 767) { checkRes = false; }
            else if ($(window).width() > 767) { checkRes = true; }

            setCol(myLeads, [3, 4, 5, 6], checkRes);
            setCol(myListings, [2, 4], checkRes);
        };

        $(window).load(resizeTables);
        $(window).bind("resize", resizeTables);

        //Initialize Reassign Modal Template
        initReassignTemplate();

        //Initialize Activities Template
        initActivitiesTemplate();
    });
    
    function initActivitiesTemplate() {
        var source = $("#modal-activity-template").html();
        var template = Handlebars.compile(source);
        $("body").append(template());
        $("#activityType").uniform();

        $("#myLeads").on("click", ".btn-called", function () {
            var idagent = $(this).closest(".btn-group").data("idagent");
            var idlead = $(this).closest(".btn-group").data("idlead");
            ProcessActivity(ActivityTypeEnum.CALLED, idlead, idagent);
        });

        $("#myLeads").on("click", ".btn-emailsent", function () {
            var idagent = $(this).closest(".btn-group").data("idagent");
            var idlead = $(this).closest(".btn-group").data("idlead");
            ProcessActivity(ActivityTypeEnum.EMAILSENT, idlead, idagent);
        });

        $("#myLeads").on("click", ".dropdown-default", function () {
            var idagent = $(this).closest(".btn-group").data("idagent");
            var idlead = $(this).closest(".btn-group").data("idlead");
            ProcessActivity(ActivityTypeEnum.DEFAULT, idlead, idagent);
        });
    }
    
    function initReassignTemplate() {
        var source = $("#modal-reassign-template").html();
        var template = Handlebars.compile(source);

        $.ajax({
            type: "POST",
            url: "Includes/ajax/agent.aspx",
            success: function (response, textStatus, jqXHR) {
                var context = { agents: eval(response) };
                $("body").append(template(context));
                $(".chzn-select").select2();
            }
        });

        $("#myLeads").on("click", ".btn-reassign", function () {
            var idagent = $(this).closest(".btn-group").data("idagent");
            var idlead = $(this).closest(".btn-group").data("idlead");
            ProcessLead(idlead, idagent);
        });
    }

    function ProcessActivity(activityType, idlead, idagent) {
        $("#modal-btn-activity").off();
        $("#modal-btn-activity").on("click", function () {
            //lets remove the idwebsite prefix from idagent
            $.ajax({
                url: "Includes/ajax/leads.aspx",
                data: {
                    "action": 'AddLeadActivity',
                    "params": JSON.stringify(
                        {
                            'idlead': idlead,
                            'comments': $("#txtComments").val(),
                            'idagent':idagent,
                            'activitytype': $("#activityType").val()
                        })
                },
                success: function () {
                    $("#modal-activity-form").modal('hide');
                }
            });
        });
        console.log(activityType);
        console.log($("#activityType").val());
        $("#activityType").uniform($("#activityType option[value='" + activityType + "']").prop("selected", "selected")); 
       $("#modal-activity-form").modal('show');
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
                    $("#modal-reassign-form").modal('hide');
                }
            });
        });
      
        $("#drdAgents").select2("val", idagent);
        $("#modal-reassign-form").modal('show');

    }

    function setCol(oTable, arr, bool) {
        for (var i = 0; i < arr.length; i++) {
            oTable.fnSetColumnVis(arr[i], bool);
        }
    }

    //ACTIVITY TYPE enumerator
    ActivityTypeEnum = {
        DEFAULT:-1,
        EMAILSENT: 10,
        CALLED: 20
    };
</script> 
    
</asp:Content>
  
