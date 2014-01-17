<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LeadManager.aspx.cs" Inherits="LeadManagement.LeadManager" MasterPageFile="Site.Master" %>
<%@ MasterType virtualpath="~/Site.master" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="MainContent">

<div class="container">
    <div class="row">
        <div class="area-top clearfix">
            <div class="pull-left header">
                <h3 class="title"><i class="icon-user"></i>Leads</h3>
                <h5><span>Welcome <b><%=Master.curLoginUser.GetName() %></b><br/></span></h5>
            </div>

            <ul class="list-inline pull-right sparkline-box">
                <li class="sparkline-row">
                    <h4 class="blue"><span>Total Leads</span>&nbsp;</h4>
                    <div class="sparkline"></div>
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
                <span class="breadcrumb-label"><i class="icon-inbox"></i> Home</span>
                <span class="breadcrumb-arrow"><span></span></span>
            </div>      

            <div class="breadcrumb-button">
                <span class="breadcrumb-label">
                <i class="icon-user"></i> Leads
                </span>
                <span class="breadcrumb-arrow"><span></span></span>
            </div>
        </div>
    </div>
</div>

<div class="container">
    <div class="box">
        <div class="box-header">
            <span class="title">Web Leads</span>
        </div>

        <div class="box-content">
            <div id="myLeads">
                <table cellpadding="0" cellspacing="0" border="0">
                    <thead>
                        <tr>
                            <th><div>Name</div></th>
                            <th><div>Phone</div></th>
                            <th><div>Status</div></th>
                            <th><div>Last Active</div></th>
                            <th><div>Agent Name</div></th>
                            <th><div>My Portfolio</div></th>
                            <th></th>
                        </tr>
                    </thead>
                    <tbody></tbody>
                </table>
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
                    <h6 id="modal-formLabel">{{Title}}</h6>
                </div>
                <div class="modal-body">
                    <form id="frm_activity" class="form-horizontal fill-up separate-sections" >
                    {{#if ShowActivityTypeDropdown}}
                            <label>Activity Type</label>
                            <select id="activityType">
                                <option value="0">--Select Activity--</option>
                                <option value="10">Email Sent</option>
                                <option value="20">Called</option>                                
                            </select>
                    {{/if}}                 
                            <div class="divider"></div>                   
                            <label>{{CommentsLabel}}</label>
                            <textarea rows="6" id="txtComments" class="validate[required] textarea" data-prompt-position="topLeft" data-errormessage-value-missing="Your {{CommentsLabel}}  Required!"/>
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
        <button class="btn btn-default dropdown-default activity" data-type='0'><i class="icon-cog"></i> Follow-Up</button>
        <button class="btn btn-default dropdown-toggle" data-toggle="dropdown"><span class="caret"></span></button>
        <ul class="dropdown-menu">
            <li><a href="javascript:void(0)" class="activity" data-type='10'>Email Sent</a></li>
            <li><a href="javascript:void(0)" class="activity" data-type='20'>Called</a></li>
            <li class="divider"></li>
            <li><a class="btn-reassign" href="javascript:void(0)" >Reassign</a></li>
            <li><a class="activity" href="javascript:void(0)" data-type='30'>Add Note</a></li>
        </ul>
    </div>
    {{/each}}
</script>

<script id="info-template" type="text/x-handlebars-template">
    <ul class="action-nav-normal">
        <li class="action-nav-button">
            <a href="#" class="tip" title="Contact Listings">
                <i class="icon-home green"></i>
            </a>
            <span class="label">{{ContactListingsCount}}</span>
        </li>
        <li class="action-nav-button">
            <a href="#" class="tip" title="Saved Listings">
                <i class="icon-home blue"></i>
            </a>
            <span class="label">{{SavedListingsCount}}</span>
        </li>
        <li class="action-nav-button">
            <a href="#" class="tip" title="Saved Searches">
                <i class="icon-search blue"></i>
            </a>
            <span class="label">{{SavedSearchesCount}}</span>
        </li>
    </ul>
</script>

           
<script type="text/javascript">

    var myLeads;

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
                });
            },
            "aoColumns": [
                { "mData": "Name" },
                { "mData": "Phone", "sWidth": "146px" },
                { "mData": "LeadStatus", "sWidth": "78px" },
                { "mData": "LastActive", "sWidth": "103px" },
                { "mData": "ContactNameAgent" },
                { "mData": null, "sWidth": "188px" },
                { "mData": null, "sWidth": "146px" }
            ],
            "aoColumnDefs": [
                { "bSearchable": false, "aTargets": [1, 2, 3, 4, 5, 6] },
                { "bSortable": false, "aTargets": [1, 5, 6] },
                { "sClass": "center", "aTargets": [2, 5, 6] }
            ],
            "fnRowCallback": function (nRow, aData, iDisplayIndex, iDisplayIndexFull) {
                $('td:eq(0)', nRow).html('<a href="LeadDetail.aspx?id=' + aData.IdLead + '">' + aData.Name + '</a>');
                if ($('td', nRow).length == 7) {
                    if (aData.ContactNameAgent == null) { $('td:eq(4)', nRow).html('[unassigned]'); }

                    infoContext = { ContactListingsCount: aData.ContactListingsCount, SavedListingsCount: aData.SavedListingsCount, SavedSearchesCount: aData.SavedSearchesCount };
                    $('td:eq(5)', nRow).html(infoTemplate(infoContext)).find('.tip').tooltip();

                    actionContext = { row: [{ idlead: aData.IdLead, idagent: aData.ContactIdAgent}] };
                    $('td:eq(6)', nRow).html(actionTemplate(actionContext));
                }
            }
        });

        //responsive table
        var checkRes = true;
        var resizeTables = function () {
            if ($(window).width() < 767) { checkRes = false; }
            else if ($(window).width() > 767) { checkRes = true; }

            setCol(myLeads, [3, 4, 5, 6], checkRes);
        };

        $(window).load(resizeTables);
        $(window).bind("resize", resizeTables);

        //Initialize Reassign Modal Template
        initReassignTemplate();

        //Initialize Activities Template
        initActivitiesTemplate();

        //getting latest lead count for stats bar
        GetLatestLeadCounts();
    });

    function GetLatestLeadCounts() {
        //        var source = $("#latest-messages-template").html();
        //        var template = Handlebars.compile(source);
        $.ajax({
            type: "POST",
            url: "Includes/ajax/stats.aspx",
            data: {
                "action": 'GetLeadCount'
            },
            success: function (response, textStatus, jqXHR) {
                var response = jQuery.parseJSON(response);
                $(".area-top .sparkline-box div.sparkline").sparkline(response, { type: 'bar', height: '29px', barColor: '#6e97aa', barWidth: '5' });
            }
        });
    }

    function initActivitiesTemplate() {

        $("#myLeads").on("click", ".activity", function () {
            var idagent = $(this).closest(".btn-group").data("idagent");
            var idlead = $(this).closest(".btn-group").data("idlead");
            var activityType = $(this).data("type");
            AppendActivityTemplate(activityType);
            ProcessActivity(activityType, idlead, idagent);
        });
    }


    function AppendActivityTemplate(activityTypeEnum) {
        var source = $("#modal-activity-template").html();
        var template = null;
        var context = { Title: '', CommentsLabel: '', ShowActivityTypeDropdown: false };

        if ($('#modal-activity-form')) {
            //TODO:QUESTION TO BRIAN - how to make the form not cache the result of previous transformation - this way? fishy...
            $('#modal-activity-form').remove();
        }


        switch (activityTypeEnum) {
            case ActivityTypeEnum.ADDNOTE:
                {
                    template = Handlebars.compile(source);
                    context.Title = "Add Notes";
                    context.CommentsLabel = "Notes";
                    context.ShowActivityTypeDropdown = false;
                    $("body").append(template(context));
                    break;
                }
            default:
                {
                    template = Handlebars.compile(source);
                    context.Title = "New Lead Activity";
                    context.CommentsLabel = "Comments";
                    context.ShowActivityTypeDropdown = true;
                    $("body").append(template(context));
                    $("#activityType").uniform();
                    break;
                }
        }
    }

    function initReassignTemplate() {
        var source = $("#modal-reassign-template").html();
        var template = Handlebars.compile(source);

        $.ajax({
            type: "POST",
            url: "Includes/ajax/agent.aspx",
            success: function (response, textStatus, jqXHR) {
                var context = { agents: jQuery.parseJSON(response) };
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

        $("#frm_activity textarea").off();

        $("#frm_activity textarea").on("click", function () {
            $("#frm_activity").validationEngine('hide');
        });

        $("#modal-btn-activity").off();
        $("#modal-btn-activity").on("click", function () {

            if ($("#frm_activity").validationEngine("validate")) {

                $.ajax({
                    url: "Includes/ajax/leads.aspx",
                    data: {
                        "action": 'AddLeadActivity',
                        "params": JSON.stringify(
                        {
                            'idlead': idlead,
                            'comments': $("#txtComments").val(),
                            'idagent': idagent,
                            'activitytype': (activityType == ActivityTypeEnum.ADDNOTE) ? ActivityTypeEnum.ADDNOTE : $("#activityType").val()
                        })
                    },
                    success: function (data) {
                        var response = jQuery.parseJSON(data);
                        ShowActionStatus(response.Status, activityType);
                        myLeads.fnReloadAjax();
                        $("#modal-activity-form").modal('hide');
                    }
                });
            }

        });

        //if the control was loaded in Activity modal 
        if ($("#activityType")) {
            $("#activityType").uniform($("#activityType option[value='" + activityType + "']").prop("selected", "selected"));
        }
        $("#modal-activity-form").modal('show');
    }

    function ProcessLead(idlead, idagent) {
        $("#modal-btn-submit").off();
        $("#modal-btn-submit").on("click", function () {
            //lets remove the idwebsite prefix from idagent
            $.ajax({
                url: "Includes/ajax/leads.aspx",
                data: {
                    "action": 'ReassignLead',
                    "params": JSON.stringify(
                        {
                            'idlead': idlead,
                            'idagent': $("#drdAgents").val()
                        })
                },
                success: function (data) {
                    var response = jQuery.parseJSON(data);
                    //show the status 
                    ShowActionStatus(response.Status, ActivityTypeEnum.REASSIGNLEAD);
                    
                    myLeads.fnReloadAjax();
                    $("#modal-reassign-form").modal('hide');


                }
            });
        });

        $("#drdAgents").select2("val", idagent);
        $("#modal-reassign-form").modal('show');

    }
    
    function ShowActionStatus(status, activityType) {
        var error = { title: '', text: '' };
        var success = { title: '', text: '' };

        switch (activityType) {
            case ActivityTypeEnum.REASSIGNLEAD:
                {
                    success.title = "Reassign Success";
                    success.text = "The lead has been successfully reasigned!";
                    error.title = "Reassign Error";
                    error.text = "Reassign lead failed. Please, try again.";
                    break;
                }
            case ActivityTypeEnum.EMAILSENT:
            case ActivityTypeEnum.CALLED:
                {
                    success.title = "Add Lead Activity Success";
                    success.text = "The activity has been successfully added!";
                    error.title = "Add Lead Activity Error";
                    error.text = "Add activity failed. Please, try again.";
                    break;
                }
            case ActivityTypeEnum.ADDNOTE:
                {
                    success.title = "Add Notes Success";
                    success.text = "The notes has been successfully added!";
                    error.title = "Add Notes Error";
                    error.text = "Add Notes failed. Please, try again.";
                    break;
                }
        }
        if (status) {
            Growl.success(success);
        } else {
            Growl.error(error);
        }
    }

    function setCol(oTable, arr, bool) {
        for (var i = 0; i < arr.length; i++) {
            oTable.fnSetColumnVis(arr[i], bool);
        }
    }

    //ACTIVITY TYPE enumerator
    ActivityTypeEnum = {
        DEFAULT: 0,
        REASSIGNLEAD:1,
        EMAILSENT: 10,
        CALLED: 20,
        ADDNOTE: 30
    };

</script> 
    
</asp:Content>
  
