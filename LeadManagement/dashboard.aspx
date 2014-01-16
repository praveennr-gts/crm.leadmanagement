<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="dashboard.aspx.cs" Inherits="LeadManagement.dashboard" MasterPageFile="Site.Master" %>
<%@ MasterType virtualpath="~/Site.master" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="MainContent">

<div class="container">
    <div class="row">
        <div class="area-top clearfix">
            <div class="pull-left header">
                <h3 class="title"><i class="icon-dashboard"></i>Dashboard</h3>
                <h5><span>Welcome <b><%=Master.curLoginUser.GetName() %></b><br/></span></h5>
            </div>
        </div>
    </div>
</div>

<div class="container padded">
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

<div class="container">
    <div class="row">
        <div class="col-md-6">
            <div class="box">
                <div class="box-header">
                <div class="title">Calendar</div>
                </div>

                <div class="box-content">
                <div id="myCalendar"></div>
                </div>
            </div>
        </div>

        <div class="col-md-6">
            <div class="box">
                <div class="box-header">
                    <span class="title">Recent Messages</span>
                    <ul class="box-toolbar">
                        <li><span class="label label-green" id="mesNum"></span></li>
                    </ul>
                </div>
                <div id="latestMessages" class="box-content scrollable" style="height: 400px; overflow-y: auto"></div>
            </div>
        </div>
    </div>

</div>

<script id="latest-messages-template" type="text/x-handlebars-template">
    {{#each message}}
    <div class="box-section news with-icons">
      <div class="avatar blue"><i class="icon-user"></i></div>
      <div class="news-time">{{Date}}</div>
      <div class="news-content">
        <div class="news-title"><a href="/LeadDetail.aspx?id={{IdLead}}">{{Name}}</a></div>
        <div class="news-text">
          {{{Message}}}
        </div>
      </div>
    </div>
    {{/each}}
</script>
            
<script type="text/javascript">

    $(document).ready(function () {
       
        //messages
        initLatestMessagesTemplate();

        //FullCalendar
        $("#myCalendar").fullCalendar({
            header: {
                left: "prev,next",
                center: "title",
                right: "month"
            },
            height: 400,
            editable: true,
            droppable: true,
            drop: function (date, allDay) {
                var copiedEventObject, originalEventObject;
                originalEventObject = $(this).data('eventObject');
                copiedEventObject = $.extend({}, originalEventObject);
                copiedEventObject.start = date;
                copiedEventObject.allDay = allDay;
                $("#myCalendar").fullCalendar('renderEvent', copiedEventObject, true);
                if ($("#drop-remove").is(":checked")) {
                    return $(this).remove();
                }
            },
            events: [
                {
                    title: "CRM Demo",
                    start: new Date(2014, 0, 14)
                }
            ]
        });

    });

   function initLatestMessagesTemplate() {

        var source = $("#latest-messages-template").html();
        var template = Handlebars.compile(source);
        $.ajax({
            type: "POST",
            url: "Includes/ajax/stats.aspx",
            data: {
                "action": 'GetLeadMessage'
            },
            success: function (response, textStatus, jqXHR) {
                var response = jQuery.parseJSON(response);
                var context = { message: response };

                Handlebars.registerHelper('Date', function () {
                    var date = this.DateCreated.split(" ")[0].split("/");
                    var month = ["", "jan", "feb", "mar", "apr", "may", "jun", "jul", "aug", "sep", "oct", "nov", "dec"];
                    var day = (date[1].length == 1) ? "0" + date[1] : date[1];
                    month = month[date[0]];

                    return new Handlebars.SafeString("<span>" + day + "</span>" + month);
                });

                $("#latestMessages").html(template(context));
                $("#mesNum").html(response.length);
            }
        });
                
    }

</script> 
    
</asp:Content>
  
