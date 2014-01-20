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

<div class="container">
    <div class="row">
        <div id="toolBar" class="col-md-6 action-nav-normal action-nav-line">
            <div class="row action-nav-row">
                <div class="col-sm-3 action-nav-button">
                    <a href="javascript:void(0);" id="btnAdd">                      
                        <span>Add Lead</span>
                    </a>
                    <span class="triangle-button red"><i class="icon-pencil"></i></span>
                </div>
            </div>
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

<script id="action-template" type="text/x-handlebars-template">
    {{#each row}}
    <div class="btn-group" data-idagent="{{idagent}}" data-idlead="{{idlead}}">
        <button class="btn btn-default dropdown-default activity" data-type='0'><i class="icon-cog"></i> Follow-Up</button>
        <button class="btn btn-default dropdown-toggle" data-toggle="dropdown"><span class="caret"></span></button>
        <ul class="dropdown-menu">
            <li><a href="javascript:void(0)" class="activity" data-type='10'>Email Sent</a></li>
            <li><a href="javascript:void(0)" class="activity" data-type='20'>Called</a></li>
            <li class="divider"></li>
            <li><a href="javascript:void(0)" class="activity" data-type='1' >Reassign</a></li>
            <li><a href="javascript:void(0)" class="activity" data-type='30'>Add Note</a></li>
        </ul>
    </div>
    {{/each}}
</script>

<script id="portfolio-template" type="text/x-handlebars-template">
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
        var infoTemplate = Handlebars.compile($("#portfolio-template").html());
        var actionTemplate = Handlebars.compile($("#action-template").html());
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

        initLeadAction();

        //getting latest lead count for stats bar
        GetLatestLeadCounts();
    });

    function setCol(oTable, arr, bool) {
        for (var i = 0; i < arr.length; i++) {
            oTable.fnSetColumnVis(arr[i], bool);
        }
    }

    function GetLatestLeadCounts() {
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

    function initLeadAction() {
        $.ajax({
            type: "POST",
            url: "Includes/ajax/agent.aspx",
            success: function (response, textStatus, jqXHR) {
                var context = { title: "Reassign Leads", agents: jQuery.parseJSON(response) };
                ModalManager.loadModal('modal-reassign', context);
            }
        });

        ModalManager.loadModal('modal-lead', { "title": "Add Lead"});

        $("#toolBar").on("click", "#btnAdd", function () {
            ProcessLead();
        });

        $("#myLeads").on("click", ".activity", function () {
            var row = $(this).closest(".btn-group");
            ProcessActivity($(this).data("type"), row.data("idlead"), row.data("idagent"));
        });
    }

      function ProcessLead() {
        var modal = ModalManager.getModal(
                'modal-lead',
                { "Name": "", "Email": "", "Phone": "", "Comments": "", "LastActive": getTodayDate() },
                {
                    "url": "Includes/ajax/leads.aspx",
                    "action": 'CreateLead',
                    "params": { },
                    "callback": function () { myLeads.fnReloadAjax(); }
                }
        );

       modal.modal("show");
    }

    function ProcessActivity(activitytype, idlead, idagent) {
        var context = {};
        var modal = null;

        switch (activitytype)
        {
            case ActivityTypeEnum.REASSIGNLEAD:
                modal = ModalManager.getModal(
                    "modal-reassign",
                    { "idagent": idagent },
                    {
                        "url": "Includes/ajax/leads.aspx",
                        "action": 'ReassignLead',
                        "params": { "idlead": idlead },
                        "callback": function () { myLeads.fnReloadAjax(); }
                    }
                );
                break;
            case ActivityTypeEnum.ADDNOTE:
                context = { title: 'Add Notes', commentsLabel: "Notes", showActivityTypeDropdown: false};
                break;
            default:
                context = {title: 'Add Activity', commentsLabel: "Comments", showActivityTypeDropdown: true};
                break;
        }
        
        modal = modal || ModalManager.loadModal(
                'modal-activity',
                context,
                { "activitytype": activitytype },
                {
                    "url": "Includes/ajax/leads.aspx",
                    "action": 'AddLeadActivity',
                    "params": { "idlead": idlead, "idagent": idagent },
                    "callback": function () { myLeads.fnReloadAjax(); }
                }
        );

        modal.modal("show");     
    }

    function setCol(oTable, arr, bool) {
        for (var i = 0; i < arr.length; i++) {
            oTable.fnSetColumnVis(arr[i], bool);
        }
    }

    function getTodayDate() {
        var today = new Date();
        var dd = today.getDate();
        var mm = today.getMonth() + 1; //January is 0!
        var yyyy = today.getFullYear();
        return mm + '/' + dd + '/' + yyyy;
    }
</script> 
    
</asp:Content>
  
